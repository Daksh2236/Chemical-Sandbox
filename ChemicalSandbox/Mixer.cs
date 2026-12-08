using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ChemicalSandbox
{

    // The result of one mix: a short title for the history list and the full text report.
    public class MixResult
    {
        public string Title { get; set; }
        public string Report { get; set; }
        public DateTime Time { get; set; }

        // What the colour box shows
        public Color Color { get; set; }
        public string ColorName { get; set; }

        public override string ToString()
        {
            return Time.ToString("HH:mm") + "   " + Title;
        }
    }

    // Finds the reaction, does the calculations and writes the report.
    // All the sentences come from the Strings files (Lang.Get), so the report is in the current language.
    public static class Mixer
    {
        public static MixResult Mix(Chemical a, double amountA, Chemical b, double amountB, bool heated)
        {
            double molesA = a.GetMoles(amountA);
            double molesB = b.GetMoles(amountB);
            string title = a.Formula + " + " + b.Formula;
            StringBuilder report = new StringBuilder();
            report.AppendLine(title);
            report.AppendLine();
            report.AppendLine(Lang.Get("Report_WhatWentIn"));
            report.AppendLine("  " + string.Format(Lang.Get("Report_Input"), a.Name, amountA, a.Unit, Round(molesA)));
            report.AppendLine("  " + string.Format(Lang.Get("Report_Input"), b.Name, amountB, b.Unit, Round(molesB)));
            if (heated)
                report.AppendLine("  " + Lang.Get("Report_Heated"));
            report.AppendLine();

            double volume = GetVolume(a, amountA) + GetVolume(b, amountB);
            MixResult result = new MixResult { Title = title, Time = DateTime.Now };

            Reaction reaction = ChemicalData.FindReaction(a, b);
            if (reaction != null && reaction.RequiresHeat && !heated)
            {
                report.AppendLine(Lang.Get("Report_NeedsHeat"));
                report.AppendLine("  " + string.Format(Lang.Get("Report_OnlyWhenHeated"), a.Name, b.Name));
                report.AppendLine("  " + Lang.Get("Report_TickHeat"));
                WriteMixture(report, a, b, result);
            }
            else if (reaction != null)
            {
                WriteReaction(report, reaction, a, molesA, molesB, volume, heated);
                result.Color = reaction.DisplayColor;
                result.ColorName = reaction.SolutionColor;
            }
            else
            {
                WriteNoReaction(report, a, b, result);
            }

            if (volume > 0)
                report.AppendLine("  " + string.Format(Lang.Get("Report_TotalVolume"), volume));

            result.Report = report.ToString();
            return result;
        }

        static void WriteReaction(StringBuilder report, Reaction reaction, Chemical a, double molesA, double molesB, double volume, bool heated)
        {
            // Line the amounts up with the order used in the reaction.
            double moles1 = reaction.Reactant1 == a ? molesA : molesB;
            double moles2 = reaction.Reactant1 == a ? molesB : molesA;

            // How many times the equation can "run" with each reactant.
            // The smaller number decides how much product is made (the limiting reactant).
            double times1 = moles1 / reaction.Coefficient1;
            double times2 = moles2 / reaction.Coefficient2;
            double times = Math.Min(times1, times2);
            double left1 = moles1 - times * reaction.Coefficient1;
            double left2 = moles2 - times * reaction.Coefficient2;

            report.AppendLine(string.Format(Lang.Get("Report_Reaction"), reaction.Type));
            report.AppendLine("  " + reaction.Equation);
            report.AppendLine();
            report.AppendLine("  " + string.Format(Lang.Get("Report_WhatYouSee"), reaction.Observation));
            report.AppendLine("  " + string.Format(Lang.Get("Report_Why"), reaction.Explanation));
            if (heated && !reaction.RequiresHeat)
                report.AppendLine("  " + Lang.Get("Report_HeatFaster"));
            report.AppendLine();
            report.AppendLine(Lang.Get("Report_Reactants"));
            WriteReactant(report, reaction.Reactant1, moles1, left1, times1 <= times2);
            WriteReactant(report, reaction.Reactant2, moles2, left2, times2 <= times1);
            report.AppendLine();

            report.AppendLine(Lang.Get("Report_Products"));
            foreach (Product product in reaction.Products)
            {
                Chemical c = product.Chemical;
                double moles = times * product.Coefficient;
                double grams = moles * c.MolarMass;
                report.AppendLine("  " + c.Name + " (" + c.Formula + ")");
                report.AppendLine("    " + string.Format(Lang.Get("Report_AmountMade"), Round(moles), Round(grams)));
                report.AppendLine("    " + string.Format(Lang.Get("Report_StateColor"), c.StateName, c.Color));
                report.AppendLine("    " + c.Properties);
            }
            report.AppendLine();

            report.AppendLine(Lang.Get(volume > 0 ? "Report_NewSolution" : "Report_WhatIsLeft"));
            report.AppendLine("  " + string.Format(Lang.Get("Report_Looks"), reaction.SolutionColor));

            // Find out if a reactant is left over.
            Chemical leftover = null;
            double leftoverMoles = 0;
            if (left1 > 0.000001) { leftover = reaction.Reactant1; leftoverMoles = left1; }
            if (left2 > 0.000001) { leftover = reaction.Reactant2; leftoverMoles = left2; }

            double litres = volume / 1000;
            if (litres == 0)
            {
                report.AppendLine("  " + Lang.Get("Report_PhNoLiquid"));
            }
            else if (leftover == ChemicalData.HydrochloricAcid)
            {
                // Strong acid left over: pH = -log[H+]
                double ph = -Math.Log10(leftoverMoles / litres);
                report.AppendLine("  " + string.Format(Lang.Get("Report_PhExtraHCl"), ph.ToString("0.0"), DescribePh(ph)));
            }
            else if (leftover == ChemicalData.SodiumHydroxide)
            {
                // Strong base left over: pOH = -log[OH-], pH = 14 - pOH
                double ph = 14 + Math.Log10(leftoverMoles / litres);
                report.AppendLine("  " + string.Format(Lang.Get("Report_PhExtraNaOH"), ph.ToString("0.0"), DescribePh(ph)));
            }
            else if (leftover != null && leftover.Ph != null && (leftover.Ph < 6 || leftover.Ph > 8))
            {
                string key = leftover.Ph < 7 ? "Report_PhMoreAcidic" : "Report_PhMoreBasic";
                report.AppendLine("  " + string.Format(Lang.Get(key), reaction.ProductPh, leftover.Name));
            }
            else
            {
                report.AppendLine("  " + string.Format(Lang.Get("Report_Ph"), reaction.ProductPh, DescribePh(reaction.ProductPh)));
            }
        }

        static void WriteReactant(StringBuilder report, Chemical c, double moles, double left, bool limiting)
        {
            if (limiting)
                report.AppendLine("  " + string.Format(Lang.Get("Report_UsedUp"), c.Formula, Round(moles)));
            else
                report.AppendLine("  " + string.Format(Lang.Get("Report_LeftOver"), c.Formula, Round(moles), Round(left)));
        }

        static void WriteNoReaction(StringBuilder report, Chemical a, Chemical b, MixResult result)
        {
            if (a == b)
            {
                report.AppendLine(Lang.Get("Report_NoReaction"));
                report.AppendLine("  " + string.Format(Lang.Get("Report_SameChemical"), a.Name));
            }
            else if (a == ChemicalData.Water || b == ChemicalData.Water)
            {
                Chemical other = a == ChemicalData.Water ? b : a;
                report.AppendLine(Lang.Get("Report_Dilution"));
                report.AppendLine("  " + string.Format(Lang.Get("Report_WaterNoReact"), other.Name));
                if (other.State == "solution")
                    report.AppendLine("  " + string.Format(Lang.Get("Report_DilutionExplain"), other.Formula));
                else
                    report.AppendLine("  " + Lang.Get("Report_SolidInWater"));
                report.AppendLine();
                report.AppendLine(Lang.Get("Report_Mixture"));
                report.AppendLine("  " + string.Format(Lang.Get("Report_InWater"), other.Name));
                result.Color = other.DisplayColor;
                result.ColorName = string.Format(Lang.Get("Report_ColorInWater"), other.Color, other.Name);
                return;
            }
            else
            {
                NoReaction known = ChemicalData.FindNoReaction(a, b);
                if (known != null)
                {
                    report.AppendLine(Lang.Get("Report_NoReaction"));
                    report.AppendLine("  " + known.Reason);
                }
                else
                {
                    report.AppendLine(Lang.Get("Report_NotInData"));
                    report.AppendLine("  " + Lang.Get("Report_NotIncluded"));
                    report.AppendLine("  " + Lang.Get("Report_RealLab"));
                }
            }
            WriteMixture(report, a, b, result);
        }

        // When nothing reacts, describe the two chemicals sitting together.
        // The colour box shows whichever chemical is coloured (white means colourless).
        static void WriteMixture(StringBuilder report, Chemical a, Chemical b, MixResult result)
        {
            report.AppendLine();
            report.AppendLine(Lang.Get("Report_Mixture"));
            report.AppendLine("  " + string.Format(Lang.Get("Report_NameColor"), a.Name, a.Color));
            report.AppendLine("  " + string.Format(Lang.Get("Report_NameColor"), b.Name, b.Color));

            Chemical shown = a.DisplayColor.ToArgb() != Color.White.ToArgb() ? a : b;
            result.Color = shown.DisplayColor;
            result.ColorName = shown.Color + " (" + shown.Name + ")";
        }

        // Volume in mL. Solids don't add any volume.
        static double GetVolume(Chemical c, double amount)
        {
            return c.IsSolid ? 0 : amount;
        }

        static string DescribePh(double ph)
        {
            if (ph < 3) return Lang.Get("Ph_StronglyAcidic");
            if (ph < 6.5) return Lang.Get("Ph_Acidic");
            if (ph <= 7.5) return Lang.Get("Ph_Neutral");
            if (ph <= 11) return Lang.Get("Ph_Basic");
            return Lang.Get("Ph_StronglyBasic");
        }

        static string Round(double value)
        {
            return value.ToString("0.####");
        }
    }

}
