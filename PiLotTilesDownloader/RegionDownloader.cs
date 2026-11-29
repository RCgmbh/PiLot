using System;
using System.Collections.Generic;
using System.Linq;

using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Prepared;

using PiLot.Model.Tiles;
using PiLot.Model.Nav;

namespace PiLot.TilesDownloader {
	
	public static class RegionDownloader {
        
        private static GeometryFactory geometryFactory = new GeometryFactory();

        internal static IEnumerable<TileInfo> GetTiles(Region pRegion, TileSource pTileSource, Int32 pZoom) {
            Polygon regionPolygon = RegionDownloader.BuildRegionPolygon(pRegion.Coordinates, pZoom);
            var prepared = PreparedGeometryFactory.Prepare(regionPolygon);
            Envelope bbox = regionPolygon.EnvelopeInternal;
            Int32 n = 1 << pZoom;
            Int32 minX = Math.Max(0, (Int32)Math.Floor(bbox.MinX));
            Int32 maxX = Math.Min(n - 1, (Int32)Math.Ceiling(bbox.MaxX));
            Int32 minY = Math.Max(0, (Int32)Math.Floor(bbox.MinY));
            Int32 maxY = Math.Min(n - 1, (Int32)Math.Ceiling(bbox.MaxY));
            for (Int32 y = minY; y <= maxY; y++) {
                for (Int32 x = minX; x <= maxX; x++) {
                    Envelope tileEnvelope = new Envelope(x, x + 1, y, y + 1);
                    var tileGeometry = RegionDownloader.geometryFactory.ToGeometry(tileEnvelope);
                    if (prepared.Intersects(tileGeometry)) {
                        yield return new TileInfo(pTileSource, pZoom, x, y);
                    } 
                }
            }
        }

        private static (double X, double Y)  LatLonToTileXY(double pLatitude, double pLongitude, int pZoom) {
            pLatitude = Math.Max(-85.05112878, Math.Min(85.05112878, pLatitude));
            Double n = 1 << pZoom;
            Double x = (pLongitude + 180.0) / 360.0 * n;
            Double latRad = pLatitude * Math.PI / 180.0;
            Double y = (1.0 - Math.Log(Math.Tan(latRad) + 1.0 / Math.Cos(latRad)) / Math.PI) / 2.0 * n;
            return (x, y);
        }

        private static Polygon BuildRegionPolygon(IEnumerable<LatLon> pGeoPoints, Int32 pZoom) {
            var coordinates = pGeoPoints.Select(p => {
                var (x, y) = LatLonToTileXY(p.Latitude.Value, p.Longitude.Value, pZoom);
                return new Coordinate(x, y);
            }).ToList();
            if (!coordinates.First().Equals2D(coordinates.Last())) {
                coordinates.Add(coordinates.First());
            }
            return RegionDownloader.geometryFactory.CreatePolygon(coordinates.ToArray());
        }
    }
}