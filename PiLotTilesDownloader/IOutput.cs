using System;
using System.Collections.Generic;

using PiLot.Model.Nav;
using PiLot.Model.Tiles;

namespace PiLot.TilesDownloader {
	
	interface IOutput {

        void ApplicationStarted();
        void DownloadStarted(List<Region> pRegions);
        void DownloadEnded();
        void RegionDownloadStarted (Region pRegion);
        void RegionDownloadEnded (Region pRegion);
        void TileSourceDownloadStarted (Region pRegion, TileSource pTileSource);
        void TileSourceDownloadEnded (Region pRegion, TileSource pTileSource);
        void ZoomLevelDownloadStarted (Region pRegion, TileSource pTileSource, Int32 pZoom);
        void ZoomLevelDownloadEnded (Region pRegion, TileSource pTileSource, Int32 pZoom);
        void TileDownloadStarted (String pUrl);
        void TileDownloadCompleted (TileInfo pTile, Double? pTileAge);
        void TileUpToDate(TileInfo pTile, Double pTileAge);
        void TileDownloadError (TileInfo pTile, Double? pTileAge);
        void TileDownloadPaused(){}
        void GeneralInfo (String pMessage);
        void GeneralError (String pMessage);

    }
}