<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true"
    CodeBehind="Unos.aspx.cs" Inherits="KorisnickiInterfejs.StavkaUnos1" %>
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

    <script type="text/javascript">

        function validirajFormu() {

            var nazivStavke = document.getElementById('<%= NazivStavkeTextBox.ClientID %>').value.trim();
            var opis = document.getElementById('<%= OpisTextBox.ClientID %>').value.trim();
            var kolicina = document.getElementById('<%= KolicinaTextBox.ClientID %>').value.trim();
            var cena = document.getElementById('<%= CenaTextBox.ClientID %>').value.trim();

            if (nazivKvara === "") {
                alert("Naziv stavke je obavezan.");
                return false;
            }

            if (opis === "") {
                alert("Opis je obavezan.");
                return false;
            }

            if (kolicina === "") {
                alert("Količina je obavezna.");
                return false;
            }

            if (isNaN(kolicina) || parseInt(kolicina) <= 0) {
                alert("Količina mora biti broj veći od 0.");
                return false;
            }

            if (cena === "") {
                alert("Cena je obavezna.");
                return false;
            }

            if (isNaN(cena) || parseFloat(cena) <= 0) {
                alert("Cena mora biti broj veći od 0.");
                return false;
            }

            if (parseFloat(cena) > 100000) {
                alert("Cena ne može biti veća od 100000 RSD.");
                return false;
            }

            return true;
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table style="width:100%;">
        <tr>
            <td class="style1">&nbsp;</td>
            <td class="style2"><strong>DODAVANJE STAVKE</strong></td>
            <td>&nbsp;</td>
        </tr>

       <tr>
            <td class="style1">
                <asp:Label ID="LabelNazivStavke" runat="server" Text="Naziv stavke"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="NazivStavkeTextBox" runat="server" Width="165px"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelOpis" runat="server" Text="Opis"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="OpisTextBox" runat="server" Width="165px" TextMode="MultiLine"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelKolicina" runat="server" Text="Količina"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="KolicinaTextBox" runat="server" Width="165px" TextMode="Number"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">
                <asp:Label ID="LabelCena" runat="server" Text="Cena"></asp:Label>
            </td>
            <td>
                 <asp:TextBox ID="CenaTextBox" runat="server" Width="165px" TextMode="Number"></asp:TextBox>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">&nbsp;</td>
            <td>
                <asp:Label ID="stLabel" runat="server" Text=""></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>

        <tr>
            <td class="style1">&nbsp;</td>
            <td style="margin-left: 40px">
                <asp:Button ID="SacuvajButton" runat="server" Text="SAČUVAJ"
                    OnClick="SacuvajButton_Click"
                    OnClientClick="return validirajFormu();"
                    />
                <asp:Button ID="OdustaniButton" runat="server" Text="Odustani"
                    OnClick="OdustaniButton_Click" />
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>