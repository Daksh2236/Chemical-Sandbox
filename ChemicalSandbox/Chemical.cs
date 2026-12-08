using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChemicalSandbox
{

    // A substance in the app. Used both for the chemicals you can pick
    // and for the products a reaction makes.
    public class Chemical
    {
        // Used to find this chemical's texts in the Strings files, e.g. "Water" -> "Water_Name"
        public string Id { get; set; }
        public string Formula { get; set; }

        // "solid", "liquid", "solution" or "gas"
        public string State { get; set; }

        // grams per mole
        public double MolarMass { get; set; }

        // moles per litre (only used for solutions)
        public double Concentration { get; set; }

        // typical pH, or null if it doesn't apply (solids, gases)
        public double? Ph { get; set; }

        // The colour shown in the colour box
        public System.Drawing.Color DisplayColor { get; set; } = System.Drawing.Color.White;

        // These texts come from the Strings files, in the current language.
        public string Name
        {
            get { return Lang.Get(Id + "_Name"); }
        }

        public string Color
        {
            get { return Lang.Get(Id + "_Color"); }
        }

        public string Properties
        {
            get { return Lang.Get(Id + "_Properties"); }
        }

        public string StateName
        {
            get { return Lang.Get("State_" + State); }
        }

        public bool IsSolid
        {
            get { return State == "solid"; }
        }

        // Solids are measured in grams, everything else in millilitres.
        public string Unit
        {
            get { return IsSolid ? "g" : "mL"; }
        }

        public double GetMoles(double amount)
        {
            if (State == "solution")
            {
                // mL -> L, then litres x concentration
                return amount / 1000 * Concentration;
            }
            // Solids: grams / molar mass.
            // Liquids (only water here): 1 mL of water weighs about 1 g, so the same formula works.
            return amount / MolarMass;
        }

        public string GetInfo()
        {
            string info = string.Format(Lang.Get("Info_Formula"), Formula) + "\n"
                        + string.Format(Lang.Get("Info_State"), StateName) + "\n"
                        + string.Format(Lang.Get("Info_MolarMass"), MolarMass) + "\n";
            if (State == "solution")
                info += string.Format(Lang.Get("Info_Concentration"), Concentration) + "\n";
            if (Ph != null)
                info += string.Format(Lang.Get("Info_Ph"), Ph) + "\n";
            info += string.Format(Lang.Get("Info_Color"), Color) + "\n" + Properties;
            return info;
        }

        // This is what the drop-down lists show.
        public override string ToString()
        {
            return Name + " (" + Formula + ")";
        }
    }
}
