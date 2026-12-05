using System;
using System.Collections.Generic;

using PiLot.Model.Nav;
using PiLot.Model.Tiles;

namespace PiLot.TilesDownloader {

	public class ConsoleOutput: IOutput{
		
		private Dictionary<String, List<Int32>> stats;
		private String lastError;
		private String lastInfo;
		private string lastStatus;

		Region currentRegion = null;

		public void ApplicationStarted(){
			Console.CursorVisible = false;
			Console.Clear();
            Console.WriteLine("***********************************");
            Console.WriteLine("* Welcome to the tiles downloader *");            
            Console.WriteLine("***********************************");
            Console.WriteLine();
			Console.CancelKeyPress += this.Console_CancelKeyPress;
		}

		public void DownloadStarted(List<Region> pRegions){
			Console.Clear();
			this.PrepareStats(pRegions);
			 this.lastStatus = $"Downloading tiles";
			this.ShowStats();
		}

		public void DownloadEnded(){
			Console.Write("Done. ");
			Console.Write("Hit any key to quit.\n");
			Console.ReadKey();
			this.CleanupConsole();
		}

		public void RegionDownloadStarted (Region pRegion){
			this.currentRegion = pRegion;
			this.lastStatus = $"Downloading tiles for region {pRegion.Name}";
			this.ShowStats();
		}

		public void RegionDownloadEnded (Region pRegion){
			this.lastInfo = $"Downloading tiles for region {pRegion.Name} done";
			this.ShowStats();
		}

		public void TileSourceDownloadStarted (Region pRegion, TileSource pTileSource){
			this.lastStatus = $"Downloading tiles for region {pRegion.Name}, tile source {pTileSource.Name}";
			this.ShowStats();
		}

		public void TileSourceDownloadEnded (Region pRegion, TileSource pTileSource){
			this.lastInfo = $"Downloading tiles for region {pRegion.Name}, tile source {pTileSource.Name} done";
			this.ShowStats();
		}

		public void ZoomLevelDownloadStarted (Region pRegion, TileSource pTileSource, Int32 pZoom){
			this.lastStatus = $"Downloading tiles for region {pRegion.Name}, tile source {pTileSource.Name}, zoom {pZoom}";
			this.ShowStats();
		}

		public void ZoomLevelDownloadEnded (Region pRegion, TileSource pTileSource, Int32 pZoom){
			this.lastInfo = $"Downloading tiles for region {pRegion.Name}, tile source {pTileSource.Name}, zoom {pZoom} done";
			this.ShowStats();
		}

		public void TileDownloadStarted (String pUrl){
			this.lastInfo = $"Downloading tile {pUrl}";
		}

		public void TileDownloadCompleted (TileInfo pTile, Double? pTileAge){
			if(pTileAge == null){
				this.stats[this.currentRegion.Name][0] ++;
			} else {
				this.stats[this.currentRegion.Name][1] ++;
			}
			this.ShowStats();
		}
		
		public void TileUpToDate(TileInfo pTile, Double pTileAge){
			this.stats[this.currentRegion.Name][2] ++;
			this.ShowStats();
		}

		public void TileDownloadError (TileInfo pTile, Double? pTileAge){
			this.stats[this.currentRegion.Name][3] ++;
			this.ShowStats();
		}

		public void GeneralInfo (String pMessage){
			this.lastInfo = pMessage;
			this.ShowStats();
		}

		public void GeneralError (String pMessage){
			this.lastError = pMessage;
			this.ShowStats();
		}

		private void Console_CancelKeyPress(object sender, ConsoleCancelEventArgs e) {
			this.CleanupConsole();
		}

		private void CleanupConsole() {
			Console.CursorVisible = true;
		}

		/// <summary>
		/// Fills this.stats. Key = region.Name, Value = [missing, outdated, uptodate, error]
		/// </summary>
		private void PrepareStats(List<Region> pRegions) {
			this.stats = new Dictionary<String, List<Int32>>();
			foreach(Region aRegion in pRegions) {
				this.stats[aRegion.Name] = new List<Int32>() { 0, 0, 0, 0 };
			}
		}

		private void ShowStats() {
			Console.SetCursorPosition(0, 0);
			Console.WriteLine(this.GetFullLine(this.lastStatus ?? ""));
			Console.WriteLine("┌──────────────────────┬────────────┬────────────┬────────────┬────────────┐");
			Console.WriteLine("│ Region               │ missing    │ outdated   │ up-to-date │ error      │");
			Console.WriteLine("├──────────────────────┼────────────┼────────────┼────────────┼────────────┤");
			String name;
			String missing, outdated, uptodate, error;
			foreach(KeyValuePair<String, List<Int32>> anItem in this.stats) {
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
			Console.WriteLine(this.GetFullLine(this.lastInfo ?? ""));
			this.WriteError(this.GetFullLine(this.lastError ?? ""));
			Console.WriteLine();
		}

        private String GetFullLine(String pMessage){
            String formatString = $"{{0, -{Console.WindowWidth}}}";
			return String.Format(formatString, pMessage).Substring(0, Console.WindowWidth);
        }

		private void WriteError(String pMessage) {
			ConsoleColor defaultColor = Console.ForegroundColor;
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine(pMessage);
			Console.ForegroundColor = defaultColor;
		}
	}
}