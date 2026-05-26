<%@ Page Title="" Language="C#" MasterPageFile="~/Stranice/Masters/StampaZaglavlje.Master" AutoEventWireup="true" CodeBehind="StampaRadnogNaloga.aspx.cs" Inherits="KorisnickiInterfejs.RadniNalogStampa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   <div class="stampa-header">
      <h2 style="text-align: center;">RADNI NALOG ZA OTKLANJANJE KVARA</h2>
   </div>
   <h2>OPŠTI PODACI</h2>
   <div class="stampa-opsti-podaci">
      <div>
         <strong>Br. radnog naloga:</strong> 
         <asp:Label ID="LabelBroj" runat="server" />
      </div>
      <div>
         <strong>Datum prijave:</strong> 
         <asp:Label ID="LabelDatum" runat="server" />
      </div>
      <div>
         <strong>Stan:</strong> 
         <asp:Label ID="LabelStan" runat="server" />
      </div>
      <div>
         <strong>Adresa:</strong> 
         <asp:Label ID="LabelAdresa" runat="server" />
      </div>
      <div>
         <strong>Stanar:</strong> 
         <asp:Label ID="LabelStanari" runat="server" />
      </div>
      <div>
         <strong>Vrsta kvara:</strong> 
         <asp:Label ID="LabelVrsta" runat="server" />
      </div>
      <div>
         <strong>Prioritet:</strong> 
         <asp:Label ID="LabelPrioritet" runat="server" />
      </div>
   </div>
   <br />
   <div class="stampa-tabela">
      <asp:GridView ID="NaloziGridView" runat="server" AutoGenerateColumns="False" Width="100%" EmptyDataText="Nema unete stavke za ovaj radni nalog.">
         <Columns>
            <asp:TemplateField HeaderText="Redni br.">
               <ItemTemplate>
                  <%# Container.DataItemIndex + 1 %>
               </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="StavkaId" HeaderText="ID stavke" Visible="false" />
            <asp:BoundField DataField="NazivStavke" HeaderText="Naziv stavke" />
            <asp:BoundField DataField="Opis" HeaderText="Opis kvara" />
            <asp:BoundField DataField="Kolicina" HeaderText="Kolicina" />
            <asp:BoundField DataField="Cena" HeaderText="Cena" DataFormatString="{0:N2} RSD" />
            <asp:BoundField DataField="Ukupno" HeaderText="Ukupno" DataFormatString="{0:N2} RSD" />
         </Columns>
      </asp:GridView>
   </div>
   <div class="stampa-ukupno" style="margin-top: 24px; text-align: left">
      <strong>Ukupna vrednost:</strong>
      <asp:Label ID="LabelUkupno" runat="server" />
      RSD
   </div>
   <div class="potpisi">
      <div class="potpis">
         <div class="linija"></div>
         <p>Stanar</p>
      </div>
      <div class="potpis">
         <div class="linija"></div>
         <p>Izvršilac</p>
      </div>
      <div class="potpis">
         <div class="linija"></div>
         <p>Odobrava</p>
      </div>
   </div>
</asp:Content>