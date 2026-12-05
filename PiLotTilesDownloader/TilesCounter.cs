using System;

namespace PiLot.TilesDownloader {

	public class TilesCounter{

		public TilesCounter(){
			this.Reset();
		}

		public Int32 Missing { get; private set; }

		public Int32 Outdated { get; private set; }

		public Int32 UpToDate { get; private set; }

		public Int32 Error { get; private set; }

		public Double AverageAge { get; private set; }

		public void AddMissing(){
			this.Missing ++;
		}

		public void AddOutdated(Double pAge){
			this.UpdateAverageAge(pAge);
			this.Outdated ++;
		}

		public void AddUpToDate(Double pAge){
			this.UpdateAverageAge(pAge);
			this.UpToDate ++;
		}

		public void AddError(Double? pAge){
			this.Error ++;
			if (pAge != null){
				this.AddOutdated(pAge.Value);
			} else {
				this.AddMissing();
			}
		}

		public void Reset(){
			this.Missing = 0;
			this.Outdated = 0;
			this.UpToDate = 0;
			this.Error = 0;
			this.AverageAge = 0;
		}

		private void UpdateAverageAge(Double pAge){
			Int32 existingTiles = this.Outdated + this.UpToDate;
			this.AverageAge = (this.AverageAge * existingTiles + pAge) / (existingTiles + 1);
		}
	}
}