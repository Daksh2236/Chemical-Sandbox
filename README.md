# Chemical Sandbox

A C# Windows Forms app for exploring chemical reactions. Pick two chemicals, enter amounts and press **Mix**.
The app tells you what forms: the balanced equation, moles used and made, the limiting reactant,
the pH and colour of the new solution, and the properties of each product.

Team: Chen, Mohammad, Daksh. Application Development, Fall 2026.

## How to run

Windows only. Open `ChemicalSandbox.slnx` in **Visual Studio 2026** (with the **.NET desktop development** workload)
and press **F5**. The project targets .NET Framework 4.8, which is already installed on Windows 10 and 11.

## Features

| # | Feature | Member |
|---|---|---|
| 1 | Main window with chemical pickers, buttons, history and result areas | Chen |
| 2 | Chemical selection from drop-down lists (`ComboBox`) | Chen |
| 3 | Amount input with units (g or mL), input checking and Clear | Chen |
| 4 | Swap button to switch the two chemicals and amounts | Chen |
| 5 | Colour box showing the colour of the result | Chen |
| 6 | Reaction matching (15 reactions, either order) | Mohammad |
| 7 | Balanced equation, reaction type, products and their properties | Mohammad |
| 8 | Calculations: moles, limiting reactant, leftovers, product mass, pH | Mohammad |
| 9 | Result types: reaction, no reaction, dilution, not in our data | Mohammad |
| 10 | Heat condition: some reactions only happen when "Heat the mixture" is ticked | Mohammad |
| 11 | Chemical catalog: 18 chemicals with formula, state, molar mass, pH, colour, properties | Daksh |
| 12 | Search box that filters both chemical lists by name or formula | Daksh |
| 13 | Explanations: what you would see and why it happens | Daksh |
| 14 | History of every mix, saved to a file and reloaded next time, with Clear history | Daksh |
| 15 | Save a result to a .txt file and open it again later | Daksh |
| 16 | Internationalization: English, French and Spanish, switchable while the app is running | All |

## Files

| File | What it does |
|---|---|
| `Form1.cs`, `Form1.Designer.cs` | The window and what happens when you click things |
| `Chemical.cs` | The `Chemical` class: name, formula, state, molar mass, concentration, pH, colour, properties |
| `Reaction.cs` | The `Reaction`, `Product` and `NoReaction` classes |
| `ChemicalData.cs` | All the data, hardcoded: chemicals, products, reactions, "no reaction" pairs, and search |
| `Mixer.cs` | Finds the reaction, does the calculations and writes the report |
| `HistoryFile.cs` | Saves the history to `%AppData%\ChemicalSandbox\history.txt` and loads it again |
| `Lang.cs` | Internationalization: picks the language and reads its texts |
| `Strings.resx`, `Strings.fr.resx`, `Strings.es.resx` | Every text in the app, in English, French and Spanish |

## The chemistry the code uses

- **Moles:** solids `grams ÷ molar mass`, solutions `litres × concentration`.
- **Limiting reactant:** for each reactant, `moles ÷ coefficient` = how many times the equation can run.
  The smaller number wins. Products made = `that number × product coefficient`.
- **Mass of a product:** `moles × molar mass`.
- **pH:** each reaction stores the typical pH of its product solution. If extra HCl or NaOH is left over, the
  pH is calculated instead: `pH = −log[H⁺]` or `pH = 14 + log[OH⁻]`.

Values are typical figures for school lab solutions. Simplified for learning: not a lab safety reference.

## Languages

Every text the user sees is stored in three resource files with the same keys:
`Strings.resx` (English), `Strings.fr.resx` (French) and `Strings.es.resx` (Spanish).
`Lang.Get("UI_Mix")` returns the text for the language chosen in the **Language** list,
using .NET's `ResourceManager` and `CultureInfo`. The app starts in the Windows language
if it is French or Spanish, and in English otherwise.

Chemical and reaction texts use their `Id`: the chemical with `Id = "Water"` reads
`Water_Name`, `Water_Color` and `Water_Properties`; the reaction `HClNaOH` reads
`HClNaOH_Type`, `HClNaOH_Observation`, `HClNaOH_Explanation` and `HClNaOH_Color`.

To change a translation, open the `.resx` file in Visual Studio and edit the **Value** column.
To add a chemical, add its three texts to all three files.

Numbers follow the language too: `0.05` in English, `0,05` in French and Spanish.
