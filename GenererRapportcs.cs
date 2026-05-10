using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEntreeSortie
{
    internal class GenererRapportcs
    {
        public List<List<string>> GetDataFromDataGridView(DataGridView dataGridView)
        {
            var data = new List<List<string>>();
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow) continue;
                var rowData = new List<string>();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    rowData.Add(cell.Value?.ToString() ?? string.Empty);
                }
                data.Add(rowData);
            }
            return data;
        }
        public List<string> GetHeadersFromDataGridView(DataGridView dataGridView)
        {
            var headers = new List<string>();
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                headers.Add(column.HeaderText);
            }
            return headers;
        }

        public void GeneratePdfToFile(DataGridView grid, string path, string selection = "")
        {
            var headers = GetHeadersFromDataGridView(grid);
            var data = GetDataFromDataGridView(grid);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);

                    //page.Header()
                    //    .Text("GESTION D'ENTREE & SORTIE En SALLE D'EXAMEN")
                    //    .FontSize(18)
                    //    .Bold()
                    //    .AlignCenter();
                    page.Header().Column(col =>
                    {
                        // 1. Une ligne pour le logo et le titre principal
                        col.Item().Row(row =>
                        {
                            // Gauche : Informations de l'institution (ou un Logo)
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("UNIVERSITÉ ADVENTISTE DE LUKANGA").FontSize(13).Bold();
                                //c.Item().Text("Faculté des Sciences").FontSize(9);
                                // --- LOGIQUE DE CONDITION POUR LE DEUXIÈME PARAMÈTRE ---
                                if (string.IsNullOrWhiteSpace(selection))
                                {
                                    // CAS VIDE : Si rien n'est sélectionné, on met le texte par défaut
                                    c.Item().Text("").FontSize(12);
                                }
                                else
                                {
                                    // CAS REMPLI : On affiche ce qui vient du ComboBox
                                    c.Item().Text(selection).FontSize(12);
                                }
                            });

                            // Droite : Date du rapport
                            row.RelativeItem().AlignRight().Text(DateTime.Now.ToString("dd/MM/yyyy")).FontSize(13);
                        });

                        // 2. Une ligne de séparation (optionnel)
                        col.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                        // 3. Le Titre du Rapport centré
                        col.Item().PaddingTop(10).AlignCenter().Text("GESTION D'ENTREE & SORTIE EN SALLE D'EXAMEN")
                            .FontSize(16)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);

                        // 4. DÉTERMINATION DU SOUS-TITRE SELON LE TABLEAU (Logique demandée)
                        string sousTitre = "";
                        if (grid.Name == "dataCours")
                        {
                            sousTitre = "LISTE DES COURS";
                        }
                        else if (grid.Name == "table_liste")
                        {
                            sousTitre = "LISTE DES ETUDIANTS";
                        }
                        else if (grid.Name == "tableSort")
                        {
                            sousTitre = "LISTE FINALE DES ETUDIANTS (ENTREES & SORTIES)";
                        }
                        else if (grid.Name == "tableEnter")
                        {
                            sousTitre = "LISTE DES ETUDIANTS (MOUVEMENTS DES ENTREES)";
                        }
                        else
                        {
                            sousTitre = "RAPPORT GÉNÉRAL";
                        }

                        // 6. Affichage du sous-titre juste en dessous
                        col.Item().AlignCenter().Text(sousTitre)
                            .FontSize(14).SemiBold().FontColor(Colors.Grey.Medium);

                        // 7. Un espace avant le tableau
                        col.Item().PaddingBottom(10);
                    });

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            for (int i = 0; i < headers.Count; i++)
                                columns.RelativeColumn();
                        });

                        foreach (var header in headers)
                            table.Cell()
                                .Element(HeaderCellStyle)
                                .Text(header)
                                .Bold();

                        foreach (var row in data)
                            foreach (var cell in row)
                                table.Cell().Element(CellStyle).Text(cell);
                    });
                    //page.Footer().AlignRight().Text(DateTime.Now.ToString("dd/MM/yyyy"));
                });

            })
            .GeneratePdf(path);
        }
        public void PreviewPdf(DataGridView grid, string selectionFaculte = "")
        {
            string filePath = Path.Combine(Path.GetTempPath(), "rapport_preview.pdf");

            GeneratePdfToFile(grid, filePath, selectionFaculte);

            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }

        public void SavePDF(DataGridView grid, string selectionFaculte = "")
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Fichier PDF (*.pdf)|*.pdf";
                dialog.Title = "Enregistrer le rapport";
                dialog.FileName = $"Rapport_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string path = dialog.FileName;

                    GeneratePdfToFile(grid, path, selectionFaculte);

                    MessageBox.Show("PDF enregistré avec succès !");
                }
            }
        }

        IContainer CellStyle(IContainer container)
        {
            return container
                .Border(1)
                .Padding(5)
                .AlignMiddle(); // centre verticalement
        }
        IContainer HeaderCellStyle(IContainer container)
        {
            return container
                .Border(1)
                .Background(Colors.Grey.Lighten2)
                .Padding(5)
                .AlignCenter(); // centre le texte
        }
    }
}
