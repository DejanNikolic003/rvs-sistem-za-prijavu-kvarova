<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/Admin.Master" AutoEventWireup="true"
   CodeBehind="Lista.aspx.cs" Inherits="KorisnickiInterfejs.PregledRadnihNaloga1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="sekcija-liste">
        <h2 class="naslov-liste">Prijave</h2>

        <div class="filter-kartica">
            <div class="mreza-filtera">
                <div class="polje-filtera polje-filtera-siroko">
                    <label class="oznaka-polja" for="DestinacijaFilterTextBox">Stan i adresa</label>
                    <asp:TextBox ID="StanAdresaFilterBox" runat="server" CssClass="polje-unosa" />
                </div>
                <div class="polje-filtera">
                    <label class="oznaka-polja" for="DatumOdTextBox">Datum od</label>
                    <asp:TextBox ID="DatumOdTextBox" runat="server" CssClass="polje-unosa" TextMode="Date" />
                </div>
                <div class="polje-filtera">
                    <label class="oznaka-polja" for="DatumDoTextBox">Datum do</label>
                    <asp:TextBox ID="DatumDoTextBox" runat="server" CssClass="polje-unosa" TextMode="Date" />
                </div>

                <div class="akcije-filtera">
                <asp:Button ID="FiltrirajButton" runat="server" CssClass="dugme dugme-primarno" Text="Filtriraj" OnClick="FiltrirajButton_Click" />
                <asp:Button ID="ResetButton" runat="server" CssClass="dugme dugme-sekundarno" Text="Reset" OnClick="ResetButton_Click" />
                <asp:Button ID="StampaButton" runat="server" CssClass="dugme dugme-sekundarno" Text="Štampa" OnClick="StampaButton_Click" />
                </div>
            </div>
        </div>

        <div class="okvir-tabele">
            <asp:GridView ID="RadniNaloziGridView" runat="server"
                CssClass="tabela-naloga"
                AutoGenerateColumns="False"
                DataKeyNames="BrojRadnogNaloga"
                OnRowCommand="RadniNaloziGridView_RowCommand"
                OnRowDataBound="RadniNaloziGridView_RowDataBound"
                EmptyDataText="Nema radni naloga.">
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
                    <asp:TemplateField HeaderText="Akcije">
                        <ItemTemplate>
                            <div class="red-akcija-tabele">
                               <asp:Button ID="StampaButton" runat="server" CssClass="dugme dugme-primarno" Text="Štampa" CommandName="StampaNaloga"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                                <asp:Button runat="server"
                                    CssClass="dugme dugme-tabela"
                                    Text="Izmeni nalog"
                                    CommandName="IzmeniNalog"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                                <% if (Session["Uloga"].ToString() == "serviser") { %>
                                <asp:Button runat="server" ID="DodeliServiseraDugme"
                                    CssClass="dugme dugme-tabela"
                                    Text="Dodeli servisera"
                                    CommandName="DodeliServisera"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                                 <asp:Button runat="server"
                                    CssClass="dugme dugme-tabela"
                                    Text="Dodaj stavke"
                                    CommandName="DodajStavke"
                                    CommandArgument='<%# Container.DataItemIndex %>' />
                                <asp:Button runat="server"
                                    CssClass="dugme dugme-tabela dugme-opasno"
                                    Text="Obriši nalog"
                                    CommandName="ObrisiNalog"
                                    CommandArgument='<%# Container.DataItemIndex %>'
                                    OnClientClick="return confirm('Da li ste sigurni da želite da obrišete nalog?');" />

                                 <% } %>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
