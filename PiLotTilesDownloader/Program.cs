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
using PiLot.Utils.Logger;

namespace PiLot.TilesDownloader {
	
	class Program {

		private const Int32 PAUSEMS = 5000;
		private const Int32 PAUSEAFTER = 200;
		private const Int32 PAUSEOFFLINEMS = 300000; // 5'
		private const Int32 PAUSECOMPLETE = 3600000; // 1 h
		private const Int32 DEFAULTOUTDATEDDAYS = 365;
		
		private static Boolean interactiveMode = false;
		private static List<TileSource> allTileSources;
		private static List<Region> allRegions;
		private static TileDataConnector tileDataConnector;
		private static HttpClient httpClient;
		private static Dictionary<String, List<Int32>> stats;
		private static String lastError;
		private static String lastInfo;

		/// <summary>
		/// Usage for interactive mode: dotnet PiLot.TilesDownloader.dll -i
		/// </summary>
		/// <param name="args">i for interactive mode</param>
		static async Task Main(string[] args) {
			Program.Initialize();
			List<String> argsList = args.ToList();
			if (argsList.Any(a => a == "-i")) {
				Program.interactiveMode = true;
				await Program.StartInteractiveSession();
			} else {
				Logger.Log("Starting PiLot.TilesDownloader in background mode", LogLevels.INFO);
				await Program.StartBackgroundSession();
			}			
		}

		private static void Console_CancelKeyPress(object sender, ConsoleCancelEventArgs e) {
			Program.CleanupConsole();
		}

		private static void CleanupConsole() {
			Console.CursorVisible = true;
		}

		private static async Task StartInteractiveSession(){
			Console.Clear();
			List<Region> regions = Program.AskRegion();
			Console.CursorVisible = false;
			Console.Clear();
			Console.CancelKeyPress += Console_CancelKeyPress;
			await Program.StartTilesDownload(regions);
			Console.Write("Done. ");
			Console.Write("Hit any key to quit.\n");
			Console.ReadKey();
			Program.CleanupConsole();
		}

		private static async Task StartBackgroundSession(){
			if(Program.allRegions.Count > 0){
				while(true){
					await Program.StartTilesDownload(Program.allRegions);
					Program.LogAllDone();
					Thread.Sleep(Program.PAUSECOMPLETE);
				}				
			} else {
				Logger.Log("PiLot.TilesDownloader: no regions found. Exiting.", LogLevels.INFO);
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
				Char input = (Console.ReadKey().KeyChar);
				Console.WriteLine();
				if (input == '0') {
					valid = true;
					result = Program.allRegions;
				} else if (Int32.TryParse(input.ToString(), out Int32 inputNumber) && inputNumber > 0 && inputNumber <= Program.allRegions.Count) {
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
			Program.InitializeLogging();
			Program.LoadTileSources();
			Program.LoadRegions();
			Program.tileDataConnector = TileDataConnector.Instance;
			Program.PrepareHttpClient();
		}

		private static void InitializeLogging() {
			String configLogLevel = ConfigurationManager.AppSettings["logLevel"];
			LogLevels logLevel = LogLevels.ERROR;
			Enum.TryParse<LogLevels>(configLogLevel, out logLevel);
			String logfilePath = ConfigurationManager.AppSettings["logfilePath"];
			Logger.SetupLogging(logfilePath, logLevel);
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
			Program.PrepareStats(pRegions);
			Program.ShowStats();
			await Program.DownloadTiles(pRegions);
		}

		private static void PrepareStats(List<Region> pRegions) {
			Program.stats = new Dictionary<String, List<Int32>>();
			foreach(Region aRegion in pRegions) {
				Program.stats[aRegion.Name] = new List<Int32>() { 0, 0, 0, 0 };
			}
		}

		private static void PrepareHttpClient() {
			Program.httpClient = new HttpClient();
			Program.httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "image");
			Program.httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "no-cors");
			Program.httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "cross-site");
			Program.httpClient.DefaultRequestHeaders.Add("User-Agent", "PiLot map tiles download service. See github.com/RCgmbh.");
		}

		
		private static async Task DownloadTiles(List<Region> pRegions) {
			foreach(Region aRegion in pRegions){
				Int32 outdatedDays = aRegion.DownloadOutdatedDays ?? Program.DEFAULTOUTDATEDDAYS;
				DateTime maxChangeDate = DateTime.UtcNow.AddDays(outdatedDays * -1);
				Int32 pauseCounter = 0;
				Boolean doDownload, success;
				foreach(TileInfo aTileInfo in Program.ProcessRegion(aRegion)) {
					FileInfo fileInfo = Program.tileDataConnector.GetTileFile(aTileInfo);
					if(fileInfo.Exists){
						if (fileInfo.LastWriteTimeUtc < maxChangeDate) {
							doDownload = true;
							Program.stats[aRegion.Name][1]++;
						} else {
							doDownload = false;
							Program.stats[aRegion.Name][2]++;
						}
					} else {
						doDownload = true;
						Program.stats[aRegion.Name][0]++;
					}
					if(doDownload){
						success = await Program.DownloadTile(aTileInfo);
						if (!success) {
							Program.stats[aRegion.Name][3]++;
						} 
						pauseCounter++;
						if (pauseCounter >= PAUSEAFTER) {
							pauseCounter = 0;
							Thread.Sleep(Program.PAUSEMS);
						}
					}
					Program.ShowStats();
				}
			}			
		}

		private static IEnumerable<TileInfo> ProcessRegion(Region pRegion){
            if(pRegion.DownloadTileSources != null){
                for(Int32 i = 0; i < pRegion.DownloadTileSources.Length; i++){
                    TileSource tileSource = Program.allTileSources.FirstOrDefault(t => t.Name == pRegion.DownloadTileSources[i]);
                    if(tileSource != null){
                        Int32 minZoom = pRegion.DownloadMinZoom ?? tileSource.MinZoom;
                        Int32 maxZoom = pRegion.DownloadMaxZoom ?? tileSource.MaxZoom;
                        for(Int32 z = minZoom; z <= maxZoom; z++){
                            foreach(TileInfo aTileInfo in RegionDownloader.GetTiles(pRegion, tileSource, z)){
                                yield return aTileInfo;
                            }
							Program.lastInfo = $"Done with tileSource {tileSource.Name}, zoom level {z}.";
							Program.ShowStats();
							Program.LogZoomLevelDone(pRegion, tileSource, z);
                        }
                    } else {
                        Program.lastError = $"TileSource {pRegion.DownloadTileSources[i]} not found.";
						Program.ShowStats();
                    }
					Program.lastInfo = $"Done with tileSource {tileSource.Name}.";
					Program.ShowStats();
                }
            } else {
                Program.lastError = $"No TileSources defined for Region {pRegion.Name}.";
				Program.ShowStats();
            }
        }

		private static async Task<Boolean> DownloadTile(TileInfo pTile) {
			Boolean result = false;
			String url = pTile.TileSource.OnlineUrl
				.Replace("{s}", "a")
				.Replace("{z}", pTile.Zoom.ToString())
				.Replace("{x}", pTile.X.ToString())
				.Replace("{y}", pTile.Y.ToString())
			;
			try{
				HttpResponseMessage response = await Program.httpClient.GetAsync(url);
				if (response.StatusCode == System.Net.HttpStatusCode.OK) {
					Byte[] bytes = await response.Content.ReadAsByteArrayAsync();
					TileDataConnector.SaveResults saveResult = Program.tileDataConnector.SaveTile(bytes, pTile);
					if (saveResult == TileDataConnector.SaveResults.Ok) {
						Program.lastInfo = $"{url} downloaded";
						result = true;
					} else {
						Program.lastError = ($"Error saving tile. Result: {saveResult}, url: {url}");
					}
				} else {
					Program.lastError = $"{response.StatusCode}: {url}";
				}
			} catch(HttpRequestException ex){
				Logger.Log("PiLot.TilesDownloader: System seems to be offline. Waiting.", LogLevels.INFO);
				Thread.Sleep(Program.PAUSEOFFLINEMS);
			}
			catch (Exception ex){
				Program.lastError = ex.Message;
				result = false;
			}
			return result;
		}

		private static void LogZoomLevelDone(Region pRegion, TileSource pTileSource, Int32 pZoomLevel){
			if(!Program.interactiveMode){
				List<Int32> regionStats = Program.stats[pRegion.Name];
				Logger.Log($"PiLot.TilesDownloader: Region {pRegion.Name}, TileSource {pTileSource.Name}, Zoom level {pZoomLevel} done.", LogLevels.INFO);
				Logger.Log($"PiLot.TilesDownloader: {regionStats[0]} missing, {regionStats[1]} outdated, {regionStats[2]} up-to-date, {regionStats[3]} errors", LogLevels.INFO);
				regionStats = new List<Int32>() { 0, 0, 0, 0 };
			}		
		}

		private static void LogAllDone(){
			if(!Program.interactiveMode){
				Logger.Log($"PiLot.TilesDownloader: Done. Pausing for a while.", LogLevels.INFO);
			}		
		}

		private static void ShowStats() {
			if(Program.interactiveMode){
				Console.SetCursorPosition(0, 0);
				Console.WriteLine("Downloading Tiles");
				Console.WriteLine("┌──────────────────────┬────────────┬────────────┬────────────┬────────────┐");
				Console.WriteLine("│ Region               │ missing    │ outdated   │ up-to-date │ error      │");
				Console.WriteLine("├──────────────────────┼────────────┼────────────┼────────────┼────────────┤");
				String name;
				String missing, outdated, uptodate, error;
				foreach(KeyValuePair<String, List<Int32>> anItem in Program.stats) {
					name = String.Format("{0, -20}", anItem.Key);
					missing = String.Format("{0, 10}", anItem.Value[0]);
					outdated = String.Format("{0, 10}", anItem.Value[1]);
					uptodate = String.Format("{0, 10}", anItem.Value[2]);
					error = String.Format("{0, 10}", anItem.Value[3]);
					Console.WriteLine($"│ {name} │ {missing} │ {outdated} │ {uptodate} │ {error} │");
				}
				Console.WriteLine("└──────────────────────┴────────────┴────────────┴────────────┴────────────┘");
				Console.WriteLine();
				String formatString = $"{{0, -{Console.WindowWidth}}}";
				Console.WriteLine(String.Format(formatString, Program.lastInfo).Substring(0, Console.WindowWidth));
				Program.WriteError(String.Format(formatString, Program.lastError ?? "").Substring(0, Console.WindowWidth));
				Console.WriteLine();
			}
		}

		private static void WriteError(String pMessage) {
			if(Program.interactiveMode){
				ConsoleColor defaultColor = Console.ForegroundColor;
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine(pMessage);
				Console.ForegroundColor = defaultColor;
			}
		}
	}
}