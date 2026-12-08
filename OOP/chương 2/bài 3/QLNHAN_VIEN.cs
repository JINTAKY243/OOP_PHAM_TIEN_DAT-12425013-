using System;

class NhanVien
{
    // tt
    public string hoTen;
    public string maNV;
    public double luongCoBan;
    public int soNgayCong;

    // ctor
    public NhanVien(string hoTen, string maNV, double luongCoBan, int soNgayCong)
    {
        this.hoTen = hoTen;
        this.maNV = maNV;
        this.luongCoBan = luongCoBan;
        this.soNgayCong = soNgayCong;
    }

    // tinh luong
    public double tinhLuong()
    {
        return this.luongCoBan * this.soNgayCong;
    }

    // in tt
    public void hienThiThongTin()
    {
        Console.WriteLine("ma nv: " + this.maNV);
        Console.WriteLine("ho ten: " + this.hoTen);
        Console.WriteLine("luong cb: " + this.luongCoBan);
        Console.WriteLine("so ngay cong: " + this.soNgayCong);
        Console.WriteLine("tong luong: " + this.tinhLuong());
    }
}

class Program3
{
    // test ct
    static void Main(string[] args)
    {
        // tao dt
        NhanVien nv = new NhanVien("Elon Musk", "NV01", 12349786, 24);

        // goi pt in tt
        nv.hienThiThongTin();
    }
}