<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true" CodeBehind="Pocetna.aspx.cs" Inherits="KorisnickiInterfejs.WelcomeAdmin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="hero-sekcija">
        <h2>Dobrodošli</h2>
        <p class="hero-tekst">
            Prijavljeni korisnik:
            <asp:Label ID="ImePrezimeAdminaLabel" runat="server" Text="Ime i prezime"></asp:Label>
        </p>
    </div>

    <div class="mreza-akcija">
        <a class="kartica-akcije" href="RadniNalog/Unos.aspx">
            <h3>Nova prijava kvarova</h3>
            <p>Prijavite kvar</p>
        </a>
        <a class="kartica-akcije" href="RadniNalog/Lista.aspx">
            <h3>Pregled naloga</h3>
            <p>Filtriraj, ažuriraj i štampaj postojeće radne naloge.</p>
        </a>
    </div>
</asp:Content>
