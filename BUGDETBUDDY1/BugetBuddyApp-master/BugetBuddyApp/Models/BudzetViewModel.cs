using System;
using System.Collections.Generic;

namespace BugetBuddyApp.Models
{
    public class BudzetViewModel
    {
        public double UkupniPrihod { get; set; }
        public double UkupniTrosak { get; set; }
        public double Saldo { get; set; }

        public Dictionary<string, double> TroskoviPoKategoriji { get; set; } = new Dictionary<string, double>();

        // Planirani troškovi po kategorijama
        public Dictionary<string, double> PlaniraniTroskoviPoKategoriji { get; set; } = new Dictionary<string, double>();

        // Cilj štednje
        public Cilj TrenutniCilj { get; set; }
        public double ProcenatNapretka
        {
            get
            {
                if (TrenutniCilj == null || TrenutniCilj.Iznos == 0) return 0;
                return (TrenutniCilj.TrenutniNapredak / TrenutniCilj.Iznos) * 100;
            }
        }

        // Planirani troškovi
        public double UkupniPlaniraniTrosak { get; set; }
        public double PreostaliCilj
        {
            get
            {
                if (TrenutniCilj == null) return 0;
                return TrenutniCilj.Iznos - TrenutniCilj.TrenutniNapredak - UkupniPlaniraniTrosak;
            }
        }
    }
}
