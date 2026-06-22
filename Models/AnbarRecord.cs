using System;

namespace YemFabrikWeb.Models
{
    public class AnbarRecord
    {
        public int Id { get; set; }
        public string? IlkCekiTarixi { get; set; } // a1
        public decimal Brutto { get; set; } // a2
        public string? IlkCekiVaxti { get; set; } // a3
        public decimal Tara { get; set; } // a4
        public decimal Netto { get; set; } // a5
        public string? MalinAdi { get; set; } // a6
        public string? IkinciCekiTarixi { get; set; } // a7
        public string? SaheSirket { get; set; } // a8
        public string? IkinciCekiVaxti { get; set; } // a9
        public string? MashinNomresi { get; set; } // a10
        public string? Operator1 { get; set; } // a11
        public string? Operator2 { get; set; } // a12
        public string? AnbarName { get; set; } // a13
        public DateTime? Tarix { get; set; } // a14
        public string? Qeyd { get; set; } // a15
    }

    public class AnbarSummary
    {
        public decimal TotalBrutto { get; set; }
        public decimal TotalTara { get; set; }
        public decimal TotalNetto { get; set; }
        public int ActiveWeighings { get; set; }
    }

    public class AnbarFilter
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? VehicleNumber { get; set; }
        public string? ProductName { get; set; }
    }
}
