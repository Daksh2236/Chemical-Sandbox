using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChemicalSandbox
{

    public class Product
    {
        public Chemical Chemical { get; set; }
        public int Coefficient { get; set; }
    }

    // One reaction between two chemicals, with its balanced equation.
    public class Reaction
    {
        // Used to find this reaction's texts in the Strings files, e.g. "HClNaOH" -> "HClNaOH_Explanation"
        public string Id { get; set; }
        public Chemical Reactant1 { get; set; }
        public int Coefficient1 { get; set; }
        public Chemical Reactant2 { get; set; }
        public int Coefficient2 { get; set; }
        public List<Product> Products { get; set; }
        public string Equation { get; set; }

        // pH of the new solution when both reactants are used up exactly
        public double ProductPh { get; set; }
        public System.Drawing.Color DisplayColor { get; set; } = System.Drawing.Color.White;

        // true if the two chemicals only react when heated
        public bool RequiresHeat { get; set; }

        // These texts come from the Strings files, in the current language.
        public string Type
        {
            get { return Lang.Get(Id + "_Type"); }
        }

        public string Observation
        {
            get { return Lang.Get(Id + "_Observation"); }
        }

        public string Explanation
        {
            get { return Lang.Get(Id + "_Explanation"); }
        }

        // What the new solution looks like when both reactants are used up exactly
        public string SolutionColor
        {
            get { return Lang.Get(Id + "_Color"); }
        }
    }

    // Two chemicals that we know do not react, and why.
    public class NoReaction
    {
        public string Id { get; set; }
        public Chemical Chemical1 { get; set; }
        public Chemical Chemical2 { get; set; }

        public string Reason
        {
            get { return Lang.Get(Id + "_Reason"); }
        }
    }
}
