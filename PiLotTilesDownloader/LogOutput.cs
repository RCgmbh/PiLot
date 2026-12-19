using System;
using System.Collections.Generic;
using System.Configuration;

using PiLot.Model.Nav;
using PiLot.Model.Tiles;
using PiLot.Utils.Logger;

namespace PiLot.TilesDownloader {

	public class LogOutput: IOutput{

		private Boolean verbose = false;
		private TilesCounter totalTilesCounter;
		private TilesCounter regionTilesCounter;
		private TilesCounter tileSourceTilesCounter;
		private TilesCounter zoomLevelTilesCounter;

		public LogOutput(Boolean pVerbose){
			this.verbose = pVerbose;
		}

		public void ApplicationStarted(){
			this.totalTilesCounter = new TilesCounter();
			this.regionTilesCounter = new TilesCounter();
			this.tileSourceTilesCounter = new TilesCounter();
			this.zoomLevelTilesCounter = new TilesCounter();
			this.InitializeLogging();
			this.LogInfo("Starting in background mode");
		}

		public void DownloadStarted(List<Region> pRegions){ }

		public void DownloadEnded(){
			this.LogInfo("All downloads completed");
			this.LogInfo($"Missing: {this.totalTilesCounter.Missing}, outdated: {this.totalTilesCounter.Outdated}, up-to-date: {this.totalTilesCounter.UpToDate}, errors: {this.totalTilesCounter.Error}");
			this.LogInfo($"Avg tile age: {this.totalTilesCounter.AverageAge:F1} days");
			this.totalTilesCounter.Reset();
		}   

		public void RegionDownloadStarted (Region pRegion){
			if(this.verbose){
				this.LogInfo($"Starting region {pRegion.Name}");
			}
		}

		public void RegionDownloadEnded (Region pRegion){
			this.LogInfo($"{pRegion.Name} completed");
			this.LogInfo($"Missing: {this.regionTilesCounter.Missing}, outdated: {this.regionTilesCounter.Outdated}, up-to-date: {this.regionTilesCounter.UpToDate}, errors: {this.totalTilesCounter.Error}");
			this.LogInfo($"Avg tile age: {this.regionTilesCounter.AverageAge:F1} days");
			this.regionTilesCounter.Reset();
		}

		public void TileSourceDownloadStarted (Region pRegion, TileSource pTileSource){}

		public void TileSourceDownloadEnded (Region pRegion, TileSource pTileSource){
			if(this.verbose){
				this.LogInfo($"{pRegion.Name} → {pTileSource.Name} completed");
				this.LogInfo($"Missing: {this.tileSourceTilesCounter.Missing}, outdated: {this.tileSourceTilesCounter.Outdated}, up-to-date: {this.tileSourceTilesCounter.UpToDate}, errors: {this.totalTilesCounter.Error}");
				this.LogInfo($"Avg tile age: {this.tileSourceTilesCounter.AverageAge:F1} days");
				this.tileSourceTilesCounter.Reset();
			}
		}

		public void ZoomLevelDownloadStarted (Region pRegion, TileSource pTileSource, Int32 pZoom){}

		public void ZoomLevelDownloadEnded (Region pRegion, TileSource pTileSource, Int32 pZoom){
			if(this.verbose){
				this.LogInfo($"{pRegion.Name} → {pTileSource.Name} → {pZoom} completed");
				this.LogInfo($"Missing: {this.zoomLevelTilesCounter.Missing}, outdated: {this.zoomLevelTilesCounter.Outdated}, up-to-date: {this.zoomLevelTilesCounter.UpToDate}, errors: {this.totalTilesCounter.Error}");
				this.LogInfo($"Avg tile age: {this.zoomLevelTilesCounter.AverageAge:F1} days");
				this.zoomLevelTilesCounter.Reset();
			}
		}

		public void TileDownloadStarted (String pUrl){}

		public void TileDownloadCompleted (TileInfo pTile, Double? pTileAge){
			if(pTileAge == null){
				this.totalTilesCounter.AddMissing();
				this.regionTilesCounter.AddMissing();
				this.tileSourceTilesCounter.AddMissing();
				this.zoomLevelTilesCounter.AddMissing();
			} else {
				this.totalTilesCounter.AddOutdated(pTileAge.Value);
				this.regionTilesCounter.AddOutdated(pTileAge.Value);
				this.tileSourceTilesCounter.AddOutdated(pTileAge.Value);
				this.zoomLevelTilesCounter.AddOutdated(pTileAge.Value);
			}
		}
		
		public void TileUpToDate(TileInfo pTile, Double pTileAge){
			this.totalTilesCounter.AddUpToDate(pTileAge);
			this.regionTilesCounter.AddUpToDate(pTileAge);
			this.tileSourceTilesCounter.AddUpToDate(pTileAge);
			this.zoomLevelTilesCounter.AddUpToDate(pTileAge);
		}
		
		public void TileDownloadError (TileInfo pTile, Double? pTileAge){
			this.totalTilesCounter.AddError(pTileAge);
			this.regionTilesCounter.AddError(pTileAge);
			this.tileSourceTilesCounter.AddError(pTileAge);
			this.zoomLevelTilesCounter.AddError(pTileAge);
		}

        public void TileDownloadPaused(){}

		public void GeneralInfo (String pMessage){
			if(this.verbose){
				this.LogInfo(pMessage);
			}
		}

		public void GeneralError (String pMessage){
			Logger.Log($"PiLot.TilesDownloader: {pMessage}", LogLevels.ERROR);
		}

		private void InitializeLogging() {
			String configLogLevel = ConfigurationManager.AppSettings["logLevel"];
			LogLevels logLevel = LogLevels.ERROR;
			Enum.TryParse<LogLevels>(configLogLevel, out logLevel);
			String logfilePath = ConfigurationManager.AppSettings["logfilePath"];
			Logger.SetupLogging(logfilePath, logLevel);
		}

		private void LogInfo(String pMesage){
			 Logger.Log($"PiLot.TilesDownloader: {pMesage}", LogLevels.INFO);
		}
	}
}