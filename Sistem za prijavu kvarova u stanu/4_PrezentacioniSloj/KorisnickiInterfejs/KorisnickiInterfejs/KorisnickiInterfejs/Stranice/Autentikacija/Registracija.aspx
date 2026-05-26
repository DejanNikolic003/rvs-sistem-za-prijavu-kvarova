<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Registracija.Master" AutoEventWireup="true" CodeBehind="Registracija.aspx.cs" Inherits="KorisnickiInterfejs.Registracija1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        function validirajFormu() {

            var email = document.getElementById('<%= EmailTextBox.ClientID %>').value.trim();
            var sifra = document.getElementById('<%= SifraTextBox.ClientID %>').value.trim();
            var ime = document.getElementById('<%= ImeTextBox.ClientID %>').value.trim();
            var prezime = document.getElementById('<%= PrezimeTextBox.ClientID %>').value.trim();

            var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            var sifraRegex = /^(?=.*[A-Z])(?=.*\d).{8,}$/;

            if (email === "") {
                alert("Email je obavezan.");
                return false;
            }

            if (!emailRegex.test(email)) {
                alert("Unesite ispravnu email adresu.");
                return false;
            }

            if (sifra === "") {
                alert("Šifra je obavezna.");
                return false;
            }

            if (!sifraRegex.test(sifra)) {
                alert("Lozinka mora imati najmanje 8 karaktera, jedno veliko slovo i jedan broj.");
                return false;
            }


            if (ime === "") {
                alert("Ime je obavezno.");
                return false;
            }

            if (prezime === "") {
                alert("Prezime je obavezno.");
                return false;
            }

            return true;
        }
    </script>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <div class="kartica-forme">

        <div class="zaglavlje-forme">
            <h2>Registracija korisnika</h2>
            <p>Popunite podatke za kreiranje novog naloga.</p>
        </div>

        <div class="mreza-forme">

            <div class="red-forme">
                <asp:Label ID="Label5" runat="server" CssClass="oznaka-polja" Text="Email"></asp:Label>

                <asp:TextBox 
                    ID="EmailTextBox" 
                    runat="server" 
                    CssClass="polje-unosa">
                </asp:TextBox>
            </div>

            <div class="red-forme">
                <asp:Label ID="Label2" runat="server" CssClass="oznaka-polja" Text="Šifra"></asp:Label>

                <asp:TextBox 
                    ID="SifraTextBox" 
                    runat="server" 
                    CssClass="polje-unosa" 
                    TextMode="Password">
                </asp:TextBox>
            </div>

            <div class="red-forme">
                <asp:Label ID="Label4" runat="server" CssClass="oznaka-polja" Text="Ime"></asp:Label>

                <asp:TextBox 
                    ID="ImeTextBox" 
                    runat="server" 
                    CssClass="polje-unosa">
                </asp:TextBox>
            </div>

            <div class="red-forme">
                <asp:Label ID="Label1" runat="server" CssClass="oznaka-polja" Text="Prezime"></asp:Label>

                <asp:TextBox 
                    ID="PrezimeTextBox" 
                    runat="server" 
                    CssClass="polje-unosa">
                </asp:TextBox>
            </div>

            <asp:Label ID="lblStatus" runat="server" CssClass="poruka-statusa" Text=""></asp:Label>

            <div class="akcije-forme">

                <asp:Button 
                    ID="RegistracijaButton" 
                    runat="server" 
                    CssClass="dugme dugme-primarno"
                    Text="REGISTRUJ SE"
                    onclick="btnRegistracija_Click"
                    OnClientClick="return validirajFormu();"
                    />
            </div>
        </div>
    </div>

</asp:Content>