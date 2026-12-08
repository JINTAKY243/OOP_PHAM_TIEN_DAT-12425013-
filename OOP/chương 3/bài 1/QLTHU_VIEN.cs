using System;

class ThuVien
{
    // tt
    public string tenSach;
    public string maSach;
    public string tacGia;
    public int soLuong;

    // mac dinh
    public ThuVien()
    {
        this.tenSach = "";
        this.maSach = "";
        this.tacGia = "";
        this.soLuong = 0;
    }

    // co tham so
    public ThuVien(string tenSach, string maSach, string tacGia, int soLuong)
    {
        this.tenSach = tenSach;
        this.maSach = maSach;
        this.tacGia = tacGia;
        this.soLuong = soLuong;
    }

    // pt kt sl
    public void kiemTraSoLuong()
    {
        Console.WriteLine("so luong sach con lai: " + this.soLuong);
    }

    // pt them sach
    public void themSach(int soLuongThem)
    {
        this.soLuong += soLuongThem;
    }

    // pt in tt
    public void hienThiThongTin()
    {
        Console.WriteLine("ma sach: " + this.maSach);
        Console.WriteLine("ten sach: " + this.tenSach);
        Console.WriteLine("tac gia: " + this.tacGia);
        Console.WriteLine("so luong: " + this.soLuong);
    }
}

class Program2
{
    // test ct
    static void Main(string[] args)
    {
        // tao dt co tham so
        ThuVien tv = new ThuVien("Lap trinh C#", "S01", "Dat", 10);

        // goi pt
        tv.hienThiThongTin();
        tv.themSach(5);
        Console.WriteLine("--- sau khi them sach ---");
        tv.kiemTraSoLuong();
    }
}