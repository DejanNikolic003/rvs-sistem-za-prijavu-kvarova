<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true" CodeBehind="Izmena.aspx.cs" Inherits="KorisnickiInterfejs.RadniNalogIzmena1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1 {
            width: 360px;
            text-align: right;
            margin-left: 160px;
        }
        .style2 {
            font-size: medium;
        }
    </style>

     <script>

         function validirajFormu() {

                var stan = document.getElementById('<%= StanTextBox.ClientID %>').value.trim();
                var adresa = document.getElementById('<%= AdresaTextBox.ClientID %>').value.trim();
                var opis = document.getElementById('<%= OpisTextBox.ClientID %>').value.trim();

                var regexStan = /^[0-9]+$/;

                var regexAdresa = /^[A-Za-zČĆŽŠĐčćžšđ0-9\s.,-]{3,}$/;

                var regexOpis = /^[A-Za-zČĆŽŠĐčćžšđ0-9\s.,!?()\-]{3,255}$/;

                if (!regexStan.test(stan)) {
                    alert("Unesite ispravan broj stana.");
                    return false;
                }

                if (!regexAdresa.test(adresa)) {
                    alert("Unesite ispravnu adresu.");
                    return false;
                }

                if (!regexOpis.test(opis)) {
                    alert("Opis mora sadržati između 3 i 255 dozvoljenih karaktera.");
                    return false;
                }

                return true;
         }
     </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <table style="width:100%;">
        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td class="style2">
                <strong>Izmena prijave</strong>
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr>
            <td class="style1">
                <asp:Label ID="LabelStan" runat="server" Text="Stan"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="StanTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelAdresa" runat="server" Text="Adresa"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="AdresaTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelVrstaKvara" runat="server" Text="Vrsta kvara"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="VrstaKvaraDropDownList" runat="server" Width="170px" />
            </td>
            <td>&nbsp;</td>
        </tr>

         <tr>
            <td class="style1">
                <asp:Label ID="LabelOpis" runat="server" Text="Opis"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="OpisTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>


        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td>
                <asp:Label ID="stLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
            </td>
            <td>
                &nbsp;
            </td>
        </tr>

        <tr>
            <td class="style1">
                &nbsp;
            </td>
            <td style="margin-left: 40px">
                <asp:Button ID="SacuvajButton" runat="server" Text="Sačuvaj" OnClick="SacuvajButton_Click" OnClientClick="return validirajFormu();"  />
                <asp:Button ID="OdustaniButton" runat="server" Text="Odustani" OnClick="OdustaniButton_Click" />
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
           <tr>
            <td colspan="3">
                <hr />
            </td>
        </tr>

        <tr>
            <td class="style1"></td>
            <td class="style2">
                <strong>STAVKE RADNOG NALOGA</strong>
            </td>
            <td></td>
        </tr>
      <%--  --%>
        <tr>
            <td colspan="3">
                <div class="okvir-tabele">
                <asp:GridView 
                    ID="StavkeGridView" 
                    runat="server" 
                    AutoGenerateColumns="False" 
                    Width="100%"
                    CssClass="tabela-naloga"
                    DataKeyNames="StavkaId"
                    OnRowCommand="StavkeGridView_RowCommand"
                     OnRowDataBound="StavkeGridView_RowDataBound"
                    EmptyDataText="Nema unete stavke za ovaj radni nalog.">

                    <Columns>
                        <asp:BoundField DataField="StavkaId" HeaderText="ID stavke" Visible="false" />
                        <asp:BoundField DataField="NazivStavke" HeaderText="Naziv stavke" />
                        <asp:BoundField DataField="Opis" HeaderText="Opis kvara" />
                        <asp:BoundField DataField="Kolicina" HeaderText="Kolicina" />
                        <asp:BoundField DataField="Cena" HeaderText="Cena" DataFormatString="{0:N2} RSD" />
                        <asp:BoundField DataField="Ukupno" HeaderText="Ukupno" DataFormatString="{0:N2} RSD" />

                        <asp:TemplateField HeaderText="Akcije">
                            <ItemTemplate>
                                <asp:Button 
                                    ID="IzmeniBtn" 
                                    runat="server" 
                                    CssClass="dugme dugme-tabela"
                                    Text="Izmeni"
                                    CommandName="IzmeniStavku"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>" />
                                <asp:Button 
                                    ID="ObrisiBtn"
                                    runat="server"
                                    CssClass="dugme dugme-tabela dugme-opasno"
                                    Text="Obriši"
                                    CommandName="ObrisiStavku"
                                    CommandArgument="<%# ((GridViewRow)Container).RowIndex %>"
                                    OnClientClick="return confirm('Da li ste sigurni da želite da obrišete stavku?');"
                                    />
                                    
                            </ItemTemplate>
                      </asp:TemplateField>
                    </Columns>
                     
                </asp:GridView>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
