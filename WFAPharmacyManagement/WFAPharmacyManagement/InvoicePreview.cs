using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    internal static class InvoicePreview
    {
        internal static void Show(Shop shop, string id)
        {
            DataTable items=shop.Invoice(id);
            if (items.Rows.Count==0)
            {
                MessageBox.Show("No saved line items are available for this order.","Invoice");
                return;
            }
            using (var document=Create(items))
            using (var window=new Form { Text="Invoice " + id, Width=850, Height=700,
                BackColor=Views.Page, Font=Views.Body, StartPosition=FormStartPosition.CenterParent })
            using (var preview=new PrintPreviewControl { BackColor=Views.Header, Dock=DockStyle.Fill, Document=document, AutoZoom=true })
            {
                if (!document.PrinterSettings.IsValid)
                    throw new InvalidOperationException("Install a printer or Microsoft Print to PDF to preview this invoice.");
                var print=Views.ActionButton("Print / PDF",()=>{
                    using (var dialog=new PrintDialog { Document=document, UseEXDialog=true })
                        if (dialog.ShowDialog()==DialogResult.OK) document.Print();
                });
                var bar=Views.Row(Views.ActionButton("Previous",()=>preview.StartPage=Math.Max(0,preview.StartPage-1)),
                    Views.ActionButton("Next",()=>preview.StartPage++), print);
                bar.Dock=DockStyle.Top;
                bar.Height=44;
                window.Controls.Add(preview);
                window.Controls.Add(bar);
                window.ShowDialog();
            }
        }

        internal static PrintDocument Create(DataTable items)
        {
            DataRow order=items.Rows[0];
            var document=new PrintDocument { DocumentName="Invoice " + order["orderId"] };
            document.DefaultPageSettings.Margins=new Margins(50,50,55,55);
            int index=0,page=0;
            document.BeginPrint+=(s,e)=>{index=0;page=0;};
            document.PrintPage+=(s,e)=>{
                Graphics g=e.Graphics;
                Rectangle b=e.MarginBounds;
                if (b.Width<450 || b.Height<330) throw new InvalidOperationException("Choose A4 or Letter paper.");
                int x=b.Left,y=b.Top;
                using (var title=new Font(Views.Family,18,FontStyle.Bold))
                using (var body=new Font(Views.Family,10))
                using (var bold=new Font(Views.Family,10,FontStyle.Bold))
                using (var right=new StringFormat { Alignment=StringAlignment.Far })
                {
                    g.DrawString("Pharmacy invoice",title,Brushes.Black,x,y);
                    g.DrawString("Page " + (++page),body,Brushes.Black,b.Right,y+6,right);
                    y+=46;
                    g.DrawString("Order " + order["orderId"] + "     " + order["placedUtc"] + " UTC",bold,Brushes.Black,x,y);
                    y+=28;
                    string who="Shop: " + order["ownerId"] + "     Customer: " + order["staffName"];
                    g.DrawString(who,body,Brushes.Black,new RectangleF(x,y,b.Width,60));
                    y+=65;
                    Action<string,string,string,string,Font> line=(name,qty,price,sum,font)=>{
                        float width=b.Width-295;
                        int h=Math.Max(30,(int)Math.Ceiling(g.MeasureString(name,font,(int)width).Height)+8);
                        g.DrawString(name,font,Brushes.Black,new RectangleF(x,y,width,h));
                        g.DrawString(qty,font,Brushes.Black,b.Right-240,y,right);
                        g.DrawString(price,font,Brushes.Black,b.Right-135,y,right);
                        g.DrawString(sum,font,Brushes.Black,b.Right,y,right);
                        y+=h;
                    };
                    line("Medicine","Qty","Unit price","Amount",bold);
                    g.DrawLine(Pens.Gray,x,y,b.Right,y);
                    y+=10;
                    int first=index;
                    while (index<items.Rows.Count)
                    {
                        DataRow r=items.Rows[index];
                        string name=(string)r["medicineName"];
                        if (y+g.MeasureString(name,body,b.Width-295).Height+75>b.Bottom && index>first) break;
                        decimal price=(decimal)r["unitPrice"];
                        int qty=(int)r["quantity"];
                        line(name,qty.ToString(),price.ToString("N2"),(qty*price).ToString("N2"),body);
                        index++;
                    }
                    e.HasMorePages=index<items.Rows.Count;
                    g.DrawLine(Pens.Gray,x,y,b.Right,y);
                    string footer=e.HasMorePages ? "Continued on next page" : "Total   " + ((decimal)order["sales"]).ToString("N2");
                    g.DrawString(footer,bold,Brushes.Black,b.Right,y+12,right);
                }
            };
            return document;
        }
    }
}
