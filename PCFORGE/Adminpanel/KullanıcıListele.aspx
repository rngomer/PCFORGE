<%@ Page Title="" Language="C#" MasterPageFile="~/Adminpanel/AdminMaster.Master" AutoEventWireup="true" CodeBehind="KullanıcıListele.aspx.cs" Inherits="PCFORGE.Adminpanel.KullanıcıListele" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>Kullanıcı Listesi</h3>
    <div>
        <asp:ListView ID="lv_kullanıcı" runat="server" OnItemCommand="lv_kullanıcı_ItemCommand">
            <LayoutTemplate>
                <table class="tablo">
                    <thead>
                        <tr>
                            <th>Kullanıcı No</th>
                            <th>Kullanıcı Isim</th>
                            <th>Kullanıcı Soyisim</th>
                            <th>Kullanıcı Nicki</th>
                            <th>Kullanıcı Sifre</th>
                            <th>Kullanıcı Türü</th>
                            <th>Durum</th>
                            <th>Secenekler</th>
                        </tr>
                    </thead>
                    <tbody>
                    <asp:PlaceHolder ID="ItemPlaceHolder" runat="server"></asp:PlaceHolder>
                        </tbody>
                </table>
            </LayoutTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("ID") %></td>
                    <td><%# Eval("Isim") %></td>
                    <td><%# Eval("Soyisim") %></td>
                    <td><%# Eval("KullaniciAdi") %></td>
                    <td><%# Eval("Sifre") %></td>
                    <td><%# Eval("KullaniciTurSTR") %></td>
                    <td><%# Eval("DurumStr") %></td>
                     <td style="padding: 10px">
     <asp:LinkButton ID="lbtn_durumDegis" runat="server" CommandName="Degis" CommandArgument='<%# Eval("ID") %>' CssClass="DegisButon">Durum Değiş</asp:LinkButton>
     <a href="#"=<%# Eval("ID") %>'>Düzenle</a>
 </td>
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>
