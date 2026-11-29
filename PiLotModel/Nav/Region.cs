using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using PiLot.Utils;

namespace PiLot.Model.Nav {

	/// <summary>
	/// Represents a geographic region, represented by a polygon
	/// </summary>
	public class Region {

		/// <summary>
		/// Default constructor
		/// </summary>
		public Region() { }

		[JsonPropertyName("id")]
		public Int32? ID { get; set; }

		[JsonPropertyName("name")]
		public String Name { get; set; }

		[JsonPropertyName("coordinates")]
		public List<LatLon> Coordinates { get; set; }

		[JsonPropertyName("downloadTileSources")]
		public String[] DownloadTileSources { get; set; }

		[JsonPropertyName("downloadMinZoom")]
		public Int32? DownloadMinZoom { get; set; }

		[JsonPropertyName("downloadMaxZoom")]
		public Int32? DownloadMaxZoom { get; set; }

		[JsonPropertyName("downloadOutdatedDays")]
		public Int32? DownloadOutdatedDays { get; set; }

	}
}
