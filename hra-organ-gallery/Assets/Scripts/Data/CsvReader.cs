using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using CsvHelper;
using System.Globalization;

public class CSVReader
{
    public static List<RowConfocal> ReadCsv(string filePath)
    {

        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            List<RowConfocal> records = new List<RowConfocal>();

            csv.Read(); // Skip the first row (header)
            csv.ReadHeader(); // Optional: Read headers if needed

            while (csv.Read())
            {
                var record = csv.GetRecord<RowConfocal>(); // Assuming you have a Row class
                records.Add(record);
            }
            return records;
        }
    }
}

[Serializable]
public class RowConfocal
{
    [field: SerializeField] public string CELLID { get; set; }
    [field: SerializeField] public float volume { get; set; }
    [field: SerializeField] public float X_centroid { get; set; }
    [field: SerializeField] public float Y_centroid { get; set; }
    [field: SerializeField] public float Z_centroid { get; set; }
    [field: SerializeField] public float MART1 { get; set; }
    [field: SerializeField] public float SOX10 { get; set; }
    [field: SerializeField] public float CD31 { get; set; }
    [field: SerializeField] public float pMLC2 { get; set; }
    [field: SerializeField] public float CD163 { get; set; }
    [field: SerializeField] public float CD8a { get; set; }
    [field: SerializeField] public float FOXP3 { get; set; }
    [field: SerializeField] public float SOX9 { get; set; }
}