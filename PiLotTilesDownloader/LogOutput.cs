using System;
using System.Collections.Generic;
using System.Configuration;

using PiLot.Model.Nav;
using PiLot.Model.Tiles;
using PiLot.Utils.Logger;

namespace PiLot.TilesDownloader {

    public class LogOutput: IOutput{

        public void ApplicationStarted(){
            this.InitializeLogging();
            Logger.Log("Starting PiLot.TilesDownloader in background mode", LogLevels.INFO);
        }

        public void DownloadStarted(List<Region> pRegions){}

        public void DownloadEnded(){}

        public void RegionDownloadStarted (Region pRegion){}

        public void RegionDownloadEnded (Region pRegion){}

        public void TileSourceDownloadStarted (Region pRegion, TileSource pTileSource){}

        public void TileSourceDownloadEnded (Region pRegion, TileSource pTileSource){}

        public void ZoomLevelDownloadStarted (Region pRegion, TileSource pTileSource, Int32 pZoom){}

        public void ZoomLevelDownloadEnded (Region pRegion, TileSource pTileSource, Int32 pZoom){
           // Logger.Log($"PiLot.TilesDownloader: Region {pRegion.Name}, TileSource {pTileSource.Name}, Zoom level {pZoomLevel} done.", LogLevels.INFO);
           // Logger.Log($"PiLot.TilesDownloader: {regionStats[0]} missing, {regionStats[1]} outdated, {regionStats[2]} up-to-date, {regionStats[3]} errors", LogLevels.INFO);	
        }

        public void TileDownloadStarted (String pUrl){}

        public void TileDownloadCompleted (TileInfo pTile, Double? pTileAge){}
        
        public void TileUpToDate(TileInfo pTile, Double pTileAge){ }
        
        public void TileDownloadError (TileInfo pTile, Double? pTileAge){}

        public void GeneralInfo (String pMessage){

        }

        public void GeneralError (String pMessage){
            
        }

        private void InitializeLogging() {
			String configLogLevel = ConfigurationManager.AppSettings["logLevel"];
			LogLevels logLevel = LogLevels.ERROR;
			Enum.TryParse<LogLevels>(configLogLevel, out logLevel);
			String logfilePath = ConfigurationManager.AppSettings["logfilePath"];
			Logger.SetupLogging(logfilePath, logLevel);
		}

    }
}