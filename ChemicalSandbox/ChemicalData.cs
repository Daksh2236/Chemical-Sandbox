using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace ChemicalSandbox
{

    // All the chemistry data used by the app.
    // Only the numbers and formulas are here. The words (names, colours, descriptions) are in
    // Strings.resx (English), Strings.fr.resx (French) and Strings.es.resx (Spanish),
    // under keys that start with each Id, for example "Water_Name" or "HClNaOH_Explanation".
    // Molar masses, concentrations and pH values are typical values for school lab solutions.
    public static class ChemicalData
    {
        // Chemicals the user can pick:

        public static Chemical Water = new Chemical
        {
            Id = "Water",
            Formula = "H₂O",
            State = "liquid",
            MolarMass = 18.02,
            Ph = 7
        };

        public static Chemical HydrochloricAcid = new Chemical
        {
            Id = "HydrochloricAcid",
            Formula = "HCl",
            State = "solution",
            MolarMass = 36.46,
            Concentration = 1,
            Ph = 0
        };

        public static Chemical SodiumHydroxide = new Chemical
        {
            Id = "SodiumHydroxide",
            Formula = "NaOH",
            State = "solution",
            MolarMass = 40,
            Concentration = 1,
            Ph = 14
        };

        public static Chemical AceticAcid = new Chemical
        {
            Id = "AceticAcid",
            Formula = "CH₃COOH",
            State = "solution",
            MolarMass = 60.05,
            Concentration = 0.8,
            Ph = 2.4
        };

        public static Chemical SodiumBicarbonate = new Chemical
        {
            Id = "SodiumBicarbonate",
            Formula = "NaHCO₃",
            State = "solid",
            MolarMass = 84.01
        };

        public static Chemical CalciumCarbonate = new Chemical
        {
            Id = "CalciumCarbonate",
            Formula = "CaCO₃",
            State = "solid",
            MolarMass = 100.09
        };

        public static Chemical Magnesium = new Chemical
        {
            Id = "Magnesium",
            Formula = "Mg",
            State = "solid",
            MolarMass = 24.31,
            DisplayColor = Color.Silver
        };

        public static Chemical Zinc = new Chemical
        {
            Id = "Zinc",
            Formula = "Zn",
            State = "solid",
            MolarMass = 65.38,
            DisplayColor = Color.LightSteelBlue
        };

        public static Chemical Iron = new Chemical
        {
            Id = "Iron",
            Formula = "Fe",
            State = "solid",
            MolarMass = 55.85,
            DisplayColor = Color.DimGray
        };

        public static Chemical Copper = new Chemical
        {
            Id = "Copper",
            Formula = "Cu",
            State = "solid",
            MolarMass = 63.55,
            DisplayColor = Color.Peru
        };

        public static Chemical CopperSulfate = new Chemical
        {
            Id = "CopperSulfate",
            Formula = "CuSO₄",
            State = "solution",
            MolarMass = 159.61,
            Concentration = 0.5,
            Ph = 4,
            DisplayColor = Color.DeepSkyBlue
        };

        public static Chemical SilverNitrate = new Chemical
        {
            Id = "SilverNitrate",
            Formula = "AgNO₃",
            State = "solution",
            MolarMass = 169.87,
            Concentration = 0.1,
            Ph = 6
        };

        public static Chemical SodiumChloride = new Chemical
        {
            Id = "SodiumChloride",
            Formula = "NaCl",
            State = "solution",
            MolarMass = 58.44,
            Concentration = 1,
            Ph = 7
        };

        public static Chemical LeadNitrate = new Chemical
        {
            Id = "LeadNitrate",
            Formula = "Pb(NO₃)₂",
            State = "solution",
            MolarMass = 331.2,
            Concentration = 0.1,
            Ph = 4
        };

        public static Chemical PotassiumIodide = new Chemical
        {
            Id = "PotassiumIodide",
            Formula = "KI",
            State = "solution",
            MolarMass = 166,
            Concentration = 0.5,
            Ph = 7
        };

        public static Chemical BariumChloride = new Chemical
        {
            Id = "BariumChloride",
            Formula = "BaCl₂",
            State = "solution",
            MolarMass = 208.23,
            Concentration = 0.5,
            Ph = 7
        };

        public static Chemical SodiumSulfate = new Chemical
        {
            Id = "SodiumSulfate",
            Formula = "Na₂SO₄",
            State = "solution",
            MolarMass = 142.04,
            Concentration = 0.5,
            Ph = 7
        };

        public static Chemical Sulfur = new Chemical
        {
            Id = "Sulfur",
            Formula = "S",
            State = "solid",
            MolarMass = 32.06,
            DisplayColor = Color.Yellow
        };

        public static List<Chemical> Chemicals = new List<Chemical>
        {
            Water, HydrochloricAcid, SodiumHydroxide, AceticAcid, SodiumBicarbonate, CalciumCarbonate, Magnesium, Zinc, Iron, Copper, CopperSulfate, SilverNitrate, SodiumChloride, LeadNitrate, PotassiumIodide, BariumChloride, SodiumSulfate, Sulfur
        };

        // Products (only made by reactions, not in the lists):

        static Chemical SaltProduct = new Chemical
        {
            Id = "SaltProduct",
            Formula = "NaCl",
            State = "solution",
            MolarMass = 58.44
        };

        static Chemical WaterProduct = new Chemical
        {
            Id = "WaterProduct",
            Formula = "H₂O",
            State = "liquid",
            MolarMass = 18.02
        };

        static Chemical CarbonDioxide = new Chemical
        {
            Id = "CarbonDioxide",
            Formula = "CO₂",
            State = "gas",
            MolarMass = 44.01
        };

        static Chemical Hydrogen = new Chemical
        {
            Id = "Hydrogen",
            Formula = "H₂",
            State = "gas",
            MolarMass = 2.016
        };

        static Chemical SodiumAcetate = new Chemical
        {
            Id = "SodiumAcetate",
            Formula = "CH₃COONa",
            State = "solution",
            MolarMass = 82.03
        };

        static Chemical CalciumChloride = new Chemical
        {
            Id = "CalciumChloride",
            Formula = "CaCl₂",
            State = "solution",
            MolarMass = 110.98
        };

        static Chemical MagnesiumChloride = new Chemical
        {
            Id = "MagnesiumChloride",
            Formula = "MgCl₂",
            State = "solution",
            MolarMass = 95.21
        };

        static Chemical ZincChloride = new Chemical
        {
            Id = "ZincChloride",
            Formula = "ZnCl₂",
            State = "solution",
            MolarMass = 136.29
        };

        static Chemical IronSulfate = new Chemical
        {
            Id = "IronSulfate",
            Formula = "FeSO₄",
            State = "solution",
            MolarMass = 151.91
        };

        static Chemical ZincSulfate = new Chemical
        {
            Id = "ZincSulfate",
            Formula = "ZnSO₄",
            State = "solution",
            MolarMass = 161.47
        };

        static Chemical CopperMetal = new Chemical
        {
            Id = "CopperMetal",
            Formula = "Cu",
            State = "solid",
            MolarMass = 63.55
        };

        static Chemical SilverChloride = new Chemical
        {
            Id = "SilverChloride",
            Formula = "AgCl",
            State = "solid",
            MolarMass = 143.32
        };

        static Chemical SodiumNitrate = new Chemical
        {
            Id = "SodiumNitrate",
            Formula = "NaNO₃",
            State = "solution",
            MolarMass = 84.99
        };

        static Chemical CopperHydroxide = new Chemical
        {
            Id = "CopperHydroxide",
            Formula = "Cu(OH)₂",
            State = "solid",
            MolarMass = 97.56
        };

        static Chemical SodiumSulfateProduct = new Chemical
        {
            Id = "SodiumSulfateProduct",
            Formula = "Na₂SO₄",
            State = "solution",
            MolarMass = 142.04
        };

        static Chemical LeadIodide = new Chemical
        {
            Id = "LeadIodide",
            Formula = "PbI₂",
            State = "solid",
            MolarMass = 461.01
        };

        static Chemical PotassiumNitrate = new Chemical
        {
            Id = "PotassiumNitrate",
            Formula = "KNO₃",
            State = "solution",
            MolarMass = 101.1
        };

        static Chemical BariumSulfate = new Chemical
        {
            Id = "BariumSulfate",
            Formula = "BaSO₄",
            State = "solid",
            MolarMass = 233.39
        };

        static Chemical IronSulfide = new Chemical
        {
            Id = "IronSulfide",
            Formula = "FeS",
            State = "solid",
            MolarMass = 87.91
        };

        static Chemical ZincSulfide = new Chemical
        {
            Id = "ZincSulfide",
            Formula = "ZnS",
            State = "solid",
            MolarMass = 97.47
        };

        // Reactions:

        public static List<Reaction> Reactions = new List<Reaction>
        {
            new Reaction
            {
                Id = "HClNaOH",
                Reactant1 = HydrochloricAcid, Coefficient1 = 1, Reactant2 = SodiumHydroxide, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = SaltProduct, Coefficient = 1 },
                    new Product { Chemical = WaterProduct, Coefficient = 1 }
                },
                Equation = "HCl + NaOH → NaCl + H₂O",
                ProductPh = 7
            },
            new Reaction
            {
                Id = "VinegarNaOH",
                Reactant1 = AceticAcid, Coefficient1 = 1, Reactant2 = SodiumHydroxide, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = SodiumAcetate, Coefficient = 1 },
                    new Product { Chemical = WaterProduct, Coefficient = 1 }
                },
                Equation = "CH₃COOH + NaOH → CH₃COONa + H₂O",
                ProductPh = 9
            },
            new Reaction
            {
                Id = "BakingSodaVinegar",
                Reactant1 = SodiumBicarbonate, Coefficient1 = 1, Reactant2 = AceticAcid, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = SodiumAcetate, Coefficient = 1 },
                    new Product { Chemical = WaterProduct, Coefficient = 1 },
                    new Product { Chemical = CarbonDioxide, Coefficient = 1 }
                },
                Equation = "NaHCO₃ + CH₃COOH → CH₃COONa + H₂O + CO₂",
                ProductPh = 8
            },
            new Reaction
            {
                Id = "BakingSodaHCl",
                Reactant1 = SodiumBicarbonate, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = SaltProduct, Coefficient = 1 },
                    new Product { Chemical = WaterProduct, Coefficient = 1 },
                    new Product { Chemical = CarbonDioxide, Coefficient = 1 }
                },
                Equation = "NaHCO₃ + HCl → NaCl + H₂O + CO₂",
                ProductPh = 6
            },
            new Reaction
            {
                Id = "ChalkHCl",
                Reactant1 = CalciumCarbonate, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 2,
                Products = new List<Product>
                {
                    new Product { Chemical = CalciumChloride, Coefficient = 1 },
                    new Product { Chemical = WaterProduct, Coefficient = 1 },
                    new Product { Chemical = CarbonDioxide, Coefficient = 1 }
                },
                Equation = "CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂",
                ProductPh = 6
            },
            new Reaction
            {
                Id = "MagnesiumHCl",
                Reactant1 = Magnesium, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 2,
                Products = new List<Product>
                {
                    new Product { Chemical = MagnesiumChloride, Coefficient = 1 },
                    new Product { Chemical = Hydrogen, Coefficient = 1 }
                },
                Equation = "Mg + 2HCl → MgCl₂ + H₂",
                ProductPh = 7
            },
            new Reaction
            {
                Id = "ZincHCl",
                Reactant1 = Zinc, Coefficient1 = 1, Reactant2 = HydrochloricAcid, Coefficient2 = 2,
                Products = new List<Product>
                {
                    new Product { Chemical = ZincChloride, Coefficient = 1 },
                    new Product { Chemical = Hydrogen, Coefficient = 1 }
                },
                Equation = "Zn + 2HCl → ZnCl₂ + H₂",
                ProductPh = 5
            },
            new Reaction
            {
                Id = "IronCopperSulfate",
                Reactant1 = Iron, Coefficient1 = 1, Reactant2 = CopperSulfate, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = IronSulfate, Coefficient = 1 },
                    new Product { Chemical = CopperMetal, Coefficient = 1 }
                },
                Equation = "Fe + CuSO₄ → FeSO₄ + Cu",
                ProductPh = 4,
                DisplayColor = Color.PaleGreen
            },
            new Reaction
            {
                Id = "ZincCopperSulfate",
                Reactant1 = Zinc, Coefficient1 = 1, Reactant2 = CopperSulfate, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = ZincSulfate, Coefficient = 1 },
                    new Product { Chemical = CopperMetal, Coefficient = 1 }
                },
                Equation = "Zn + CuSO₄ → ZnSO₄ + Cu",
                ProductPh = 5
            },
            new Reaction
            {
                Id = "SilverNitrateSalt",
                Reactant1 = SilverNitrate, Coefficient1 = 1, Reactant2 = SodiumChloride, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = SilverChloride, Coefficient = 1 },
                    new Product { Chemical = SodiumNitrate, Coefficient = 1 }
                },
                Equation = "AgNO₃ + NaCl → AgCl + NaNO₃",
                ProductPh = 7,
                DisplayColor = Color.Gainsboro
            },
            new Reaction
            {
                Id = "CopperSulfateNaOH",
                Reactant1 = CopperSulfate, Coefficient1 = 1, Reactant2 = SodiumHydroxide, Coefficient2 = 2,
                Products = new List<Product>
                {
                    new Product { Chemical = CopperHydroxide, Coefficient = 1 },
                    new Product { Chemical = SodiumSulfateProduct, Coefficient = 1 }
                },
                Equation = "CuSO₄ + 2NaOH → Cu(OH)₂ + Na₂SO₄",
                ProductPh = 7,
                DisplayColor = Color.LightBlue
            },
            new Reaction
            {
                Id = "LeadNitrateKI",
                Reactant1 = LeadNitrate, Coefficient1 = 1, Reactant2 = PotassiumIodide, Coefficient2 = 2,
                Products = new List<Product>
                {
                    new Product { Chemical = LeadIodide, Coefficient = 1 },
                    new Product { Chemical = PotassiumNitrate, Coefficient = 2 }
                },
                Equation = "Pb(NO₃)₂ + 2KI → PbI₂ + 2KNO₃",
                ProductPh = 7,
                DisplayColor = Color.Gold
            },
            new Reaction
            {
                Id = "BariumChlorideSodiumSulfate",
                Reactant1 = BariumChloride, Coefficient1 = 1, Reactant2 = SodiumSulfate, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = BariumSulfate, Coefficient = 1 },
                    new Product { Chemical = SaltProduct, Coefficient = 2 }
                },
                Equation = "BaCl₂ + Na₂SO₄ → BaSO₄ + 2NaCl",
                ProductPh = 7,
                DisplayColor = Color.Gainsboro
            },
            new Reaction
            {
                Id = "IronSulfur",
                Reactant1 = Iron, Coefficient1 = 1, Reactant2 = Sulfur, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = IronSulfide, Coefficient = 1 }
                },
                Equation = "Fe + S → FeS",
                ProductPh = 7,
                DisplayColor = Color.FromArgb(45, 45, 45),
                RequiresHeat = true
            },
            new Reaction
            {
                Id = "ZincSulfur",
                Reactant1 = Zinc, Coefficient1 = 1, Reactant2 = Sulfur, Coefficient2 = 1,
                Products = new List<Product>
                {
                    new Product { Chemical = ZincSulfide, Coefficient = 1 }
                },
                Equation = "Zn + S → ZnS",
                ProductPh = 7,
                DisplayColor = Color.WhiteSmoke,
                RequiresHeat = true
            }
        };

        // Pairs we know do not react (the reasons are in the Strings files):

        public static List<NoReaction> NoReactions = new List<NoReaction>
        {
            new NoReaction { Id = "CopperHCl", Chemical1 = Copper, Chemical2 = HydrochloricAcid },
            new NoReaction { Id = "CopperVinegar", Chemical1 = Copper, Chemical2 = AceticAcid },
            new NoReaction { Id = "CopperNaOH", Chemical1 = Copper, Chemical2 = SodiumHydroxide },
            new NoReaction { Id = "SaltKI", Chemical1 = SodiumChloride, Chemical2 = PotassiumIodide },
            new NoReaction { Id = "SaltSodiumSulfate", Chemical1 = SodiumChloride, Chemical2 = SodiumSulfate }
        };

        // Finds the reaction between two chemicals, in either order. Returns null if there isn't one.
        public static Reaction FindReaction(Chemical a, Chemical b)
        {
            foreach (Reaction reaction in Reactions)
            {
                if ((reaction.Reactant1 == a && reaction.Reactant2 == b) ||
                    (reaction.Reactant1 == b && reaction.Reactant2 == a))
                {
                    return reaction;
                }
            }
            return null;
        }

        public static NoReaction FindNoReaction(Chemical a, Chemical b)
        {
            foreach (NoReaction pair in NoReactions)
            {
                if ((pair.Chemical1 == a && pair.Chemical2 == b) ||
                    (pair.Chemical1 == b && pair.Chemical2 == a))
                {
                    return pair;
                }
            }
            return null;
        }

        // Returns the chemicals whose name or formula contains the search text.
        // Subscripts are turned into normal digits first, so "CuSO4" finds "CuSO₄".
        public static List<Chemical> Search(string text)
        {
            List<Chemical> found = new List<Chemical>();
            string search = Plain(text.Trim());
            foreach (Chemical chemical in Chemicals)
            {
                if (Plain(chemical.Name).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    Plain(chemical.Formula).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    found.Add(chemical);
                }
            }
            return found;
        }

        // Makes text easy to compare: subscripts become normal digits,
        // and accents are removed so "acido" finds "Ácido" and "electricite" finds "électricité".
        static string Plain(string text)
        {
            string subscripts = "₀₁₂₃₄₅₆₇₈₉";
            for (int i = 0; i < 10; i++)
                text = text.Replace(subscripts[i].ToString(), i.ToString());

            StringBuilder plain = new StringBuilder();
            foreach (char c in text.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    plain.Append(c);
            }
            return plain.ToString();
        }
    }
}
