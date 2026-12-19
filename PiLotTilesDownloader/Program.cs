/*
(c) 2023 Röthenmund Consulting GmbH

This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or any later version.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.
 
The full license text is available at https://github.com/RCgmbh/PiLot/blob/master/LICENSE.
*/
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using PiLot.Config;
using PiLot.Data.Files;
using PiLot.Model.Nav;
using PiLot.Model.Tiles;

namespace PiLot.TilesDownloader {
	
	class Program {

		private enum LocalTileState {Missing, Outdated, Uptodate}

		private enum DownloadResult {Ok, Error, Offline}
		
		private const Int32 PAUSEMS = 5000;
		private const Int32 PAUSEAFTER = 200;
		private const Int32 PAUSEOFFLINEMS = 300000; // 5'
		private const Int32 PAUSECOMPLETE = 3600000; // 1 h
		private const Int32 DEFAULTOUTDATEDDAYS = 365;

		private static IOutput output;
		private static List<TileSource> allTileSources;
		private static List<Region> allRegions;
		private static TileDataConnector tileDataConnector;
		private static HttpClient httpClient;
		private static Int32 downloadCounter = 0;

		/// <summary>
		/// Usage for interactive mode: dotnet PiLot.TilesDownloader.dll -i
		/// Usage for verbose mode (only relevant in background mode): dotnet PiLot.TilesDownloader.dll -v
		/// </summary>
		/// <param name="args">i for interactive mode</param>
		static async Task Main(string[] args) {
			Program.Initialize();
			List<String> argsList = args.ToList();
			Boolean interactive = argsList.Any(a => a == "-i");
			Boolean verbose = argsList.Any(a => a == "-v");
			if (interactive) {
				Program.output = new ConsoleOutput();
			} else {
				Program.output = new LogOutput(verbose);
			}
			Program.output.ApplicationStarted();
			if (interactive) {
				await Program.StartInteractiveSession();
			} else {
				await Program.StartBackgroundSession();
			}
		}

		private static void HandleOffline(){
			Thread.Sleep(Program.PAUSEOFFLINEMS);
		}

		private static void HandleTileDownloaded(){
			Program.downloadCounter ++;
			if(Program.downloadCounter >= PAUSEAFTER){
				Program.downloadCounter = 0;
				Program.output.TileDownloadPaused();
				Thread.Sleep(Program.PAUSEMS);
			}
		}

		private static async Task StartInteractiveSession(){
			Program.LoadData();
			List<Region> regions = Program.AskRegion();
			await Program.StartTilesDownload(regions);
		}

		private static async Task StartBackgroundSession(){
			while(true){
				Program.LoadData();
				if(Program.allRegions.Count > 0){
					await Program.StartTilesDownload(Program.allRegions);
				} else {
					Program.output.GeneralInfo("PiLot.TilesDownloader: no regions found. Exiting.");
				}
				Thread.Sleep(Program.PAUSECOMPLETE);
			}			 
		}

		private static List<Region> AskRegion() {
			Boolean valid = false;
			List<Region> result = null;
			while (!valid) {
				Console.WriteLine("Please select a region.");
				Console.WriteLine("0: all regions");
				for (Int32 i = 0; i < Program.allRegions.Count; i++) {
					Console.WriteLine($"{i + 1}: {Program.allRegions[i].Name}");
				}
				string input = Console.ReadLine();
				if (input == "0") {
					valid = true;
					result = Program.allRegions;
				} else if (Int32.TryParse(input, out Int32 inputNumber) && inputNumber > 0 && inputNumber <= Program.allRegions.Count) {
					valid = true;
					result = new List<Region> { Program.allRegions[inputNumber - 1] };
				} else {
					Console.WriteLine($"Invalid entry: {input}");
					Thread.Sleep(200);
					valid = false;
				}
				Console.WriteLine();
			}
			return result;
		}

		private static void Initialize(){
			Program.tileDataConnector = TileDataConnector.Instance;
			Program.PrepareHttpClient();
		}

		private static void LoadData(){
			Program.LoadTileSources();
			Program.LoadRegions();
		}	

		private static void LoadTileSources() {
			String configDir = ConfigurationManager.AppSettings["configDir"];
            Program.allTileSources = new List<TileSource>(new TilesConfigReader(configDir).GetAllTileSources());
		}

		private static void LoadRegions() {
			String dataDir = ConfigurationManager.AppSettings["dataDir"];
            Program.allRegions = new RegionDataConnector(dataDir).ReadRegions()
				.Where(r => r.DownloadTileSources != null)
				.ToList();
		}

		private static async Task StartTilesDownload(List<Region> pRegions) {
			Program.output.DownloadStarted(pRegions);
			foreach(Region aRegion in pRegions){
				await Program.ProcessRegion(aRegion);				
			}	
			Program.output.DownloadEnded();
		}		

		private static void PrepareHttpClient() {
			Program.httpClient = new HttpClient();
			Program.httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "image");
			Program.httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "no-cors");
			Program.httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "cross-site");
			Program.httpClient.DefaultRequestHeaders.Add("User-Agent", "PiLot map tiles download service. See github.com/RCgmbh.");
		}

		private static async Task ProcessRegion(Region pRegion){
			Program.output.RegionDownloadStarted(pRegion);
            if(pRegion.DownloadTileSources != null){
                for(Int32 i = 0; i < pRegion.DownloadTileSources.Length; i++){
					Int32 outdatedDays = pRegion.DownloadOutdatedDays ?? Program.DEFAULTOUTDATEDDAYS;
                    TileSource tileSource = Program.allTileSources.FirstOrDefault(t => t.Name == pRegion.DownloadTileSources[i]);
                    if(tileSource != null){
						Program.output.TileSourceDownloadStarted(pRegion, tileSource);
                        Int32 minZoom = pRegion.DownloadMinZoom ?? tileSource.MinZoom;
                        Int32 maxZoom = pRegion.DownloadMaxZoom ?? tileSource.MaxZoom;
                        for(Int32 z = minZoom; z <= maxZoom; z++){
                            Program.output.ZoomLevelDownloadStarted(pRegion, tileSource, z);
							foreach(TileInfo aTileInfo in RegionTilesEnumerator.GetTiles(pRegion, tileSource, z)){
                                await Program.ProcessTile(aTileInfo, outdatedDays);
                            }
							Program.output.ZoomLevelDownloadEnded(pRegion, tileSource, z);
                        }
						Program.output.TileSourceDownloadEnded(pRegion, tileSource);
                    } else {
                        Program.output.GeneralError($"TileSource {pRegion.DownloadTileSources[i]} not found.");
                    }
                }
            } 
			Program.output.RegionDownloadEnded(pRegion);
        }

		private static async Task ProcessTile(TileInfo pTile, Int32 pOutdatedDays) {
			LocalTileState tileState;
			FileInfo fileInfo = Program.tileDataConnector.GetTileFile(pTile);
			Double? fileAgeDays = null;
			if(fileInfo.Exists){
				fileAgeDays = (DateTime.UtcNow - fileInfo.LastWriteTimeUtc).TotalDays;
				if (fileAgeDays > pOutdatedDays) {
					tileState = LocalTileState.Outdated;
				} else {
					tileState = LocalTileState.Uptodate;
				}
			} else {
				fileAgeDays = null;
				tileState = LocalTileState.Missing;
			}
			if(tileState == LocalTileState.Missing || tileState == LocalTileState.Outdated){
				DownloadResult downloadResult = await Program.DownloadTile(pTile);
				if (downloadResult == DownloadResult.Ok) {
					Program.output.TileDownloadCompleted(pTile, fileAgeDays);
					Program.HandleTileDownloaded();
				} else if (downloadResult == DownloadResult.Error) {
					Program.output.TileDownloadError(pTile, fileAgeDays);
				}
			} else {
				Program.output.TileUpToDate(pTile, fileAgeDays.Value);
			}
		}

		private static async Task<DownloadResult> DownloadTile(TileInfo pTile) {
			DownloadResult result;
			String url = pTile.TileSource.OnlineUrl
				.Replace("{s}", "a")
				.Replace("{z}", pTile.Zoom.ToString())
				.Replace("{x}", pTile.X.ToString())
				.Replace("{y}", pTile.Y.ToString())
			;
			try{
				Program.output.TileDownloadStarted(url);
				HttpResponseMessage response = await Program.httpClient.GetAsync(url);
				if (response.StatusCode == System.Net.HttpStatusCode.OK) {
					Byte[] bytes = await response.Content.ReadAsByteArrayAsync();
					TileDataConnector.SaveResults saveResult = Program.tileDataConnector.SaveTile(bytes, pTile);
					if (saveResult == TileDataConnector.SaveResults.Ok) {
						result = DownloadResult.Ok;
					} else {
						result = DownloadResult.Error;
						Program.output.GeneralError($"Error saving tile. Result: {saveResult}, url: {url}");
					}
				} else if (response.StatusCode == System.Net.HttpStatusCode.NoContent) {
					result = DownloadResult.Ok;
				} else {
					result = DownloadResult.Error;
					Program.output.GeneralError($"{response.StatusCode}: {url}");
				}
			} catch(HttpRequestException ex){
				result = DownloadResult.Offline;
				Program.output.GeneralInfo("PiLot.TilesDownloader: System seems to be offline. Waiting.");
				Program.HandleOffline();
			}
			catch (Exception ex){
				result = DownloadResult.Error;
				Program.output.GeneralError(ex.Message);
			}
			return result;
		}
	}
}