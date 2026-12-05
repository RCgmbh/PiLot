using System;

namespace PiLot.TilesDownloader {

    public struct TilesCounter{

        //private Int32 missing = 0;
        //private Int32 outdated = 0;
        //private Int32 upToDate = 0;
        //private Int32 error = 0;
        //private Double averageAge = 0;

        public TilesCounter(){ }

        public Int32 Missing { get; private set; } = 0;

        public Int32 Outdated { get; private set; } = 0;

        public Int32 UpToDate { get; private set; } = 0;

        public Int32 Error { get; private set; } = 0;

        public Int32 AverageAge { get; private set; } = 0;

        public void AddMissing(){
            this.Missing ++;
        }

        public void AddOutdated(Int32 pAge){
            this.UpdateAverageAge(pAge);
            this.Outdated ++;
        }

        public void AddUpToDate(Int32 pAge){
            this.UpdateAverageAge(pAge);
            this.UpToDate ++;
        }

        public void AddError(Int32? pAge){
            this.Error ++;
            if (pAge != null){
                this.AddOutdated(pAge.Value);
            } else {
                this.AddMissing();
            }
        }

        private void Reset(){
            this.Missing = 0;
            this.Outdated = 0;
            this.UpToDate = 0;
            this.Error = 0;
            this.AverageAge = 0;
        }

        private void UpdateAverageAge(Int32 pAge){
            Int32 existingTiles = this.Outdated + this.UpToDate;
            this.AverageAge = (this.AverageAge * existingTiles + pAge) / (existingTiles + 1);
        }
    }
}