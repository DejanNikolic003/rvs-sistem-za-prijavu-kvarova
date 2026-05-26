<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/StampaZaglavlje.Master" AutoEventWireup="true" CodeBehind="Stampa.aspx.cs" Inherits="KorisnickiInterfejs.Stampa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <div class="stampa-naslov-blok" style="text-align: center;">
            <h2>Nalozi</h2>
            <p>Pregled radnih naloga za štampu</p>
        </div>

        <div>
            <asp:GridView ID="NaloziGridView" runat="server"  CssClass="tabela-naloga stampa-tabela" AutoGenerateColumns="false">
                 <Columns>
                    <asp:BoundField DataField="BrojRadnogNaloga" HeaderText="Broj naloga" Visible="false" />
                    <asp:BoundField DataField="KorisnikId" HeaderText="ID korisnika" Visible="false" />
                    <asp:BoundField DataField="ServiserId" HeaderText="ID servisera" Visible="false" />
                    <asp:BoundField DataField="Stanar" HeaderText="Stanar" />
                    <asp:BoundField DataField="Serviser" HeaderText="Serviser" />
                    <asp:BoundField DataField="DatumPrijave" HeaderText="Datum prijave" DataFormatString="{0:dd.MM.yyyy}" />
                    <asp:BoundField DataField="Stan" HeaderText="Stan" />
                    <asp:BoundField DataField="Adresa" HeaderText="Adresa" />
                    <asp:BoundField DataField="Opis" HeaderText="Opis" />
                    <asp:BoundField DataField="VrstaKvara" HeaderText="Vrsta kvara" />
                    <asp:BoundField DataField="Prioritet" HeaderText="Prioritet" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="UkupnaCena" HeaderText="Ukupna vrednost" DataFormatString="{0:N2}" Visible="false" />
                </Columns>
            </asp:GridView>
        </div>


        
</asp:Content>

