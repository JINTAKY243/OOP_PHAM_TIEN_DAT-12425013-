using System;

class NhanVien
{
    // tt
    public string hoTen;
    public string maNV;
    public double luongCoBan;
    public int soNgayCong;

    // mac dinh
    public NhanVien()
    {
        this.hoTen = "";
        this.maNV = "";
        this.luongCoBan = 0;
        this.soNgayCong = 0;
    }

    // co tham so
    public NhanVien(string hoTen, string maNV, double luongCoBan, int soNgayCong)
    {
        this.hoTen = hoTen;
        this.maNV = maNV;
        this.luongCoBan = luongCoBan;
        this.soNgayCong = soNgayCong;
    }

    // pt tinh luong
    public double tinhLuong()
    {
        return this.luongCoBan * this.soNgayCong;
    }

    // pt in tt
    public void hienThiThongTin()
    {
        Console.WriteLine("ma nv: " + this.maNV);
        Console.WriteLine("ho ten: " + this.hoTen);
        Console.WriteLine("luong cb: " + this.luongCoBan);
        Console.WriteLine("so ngay cong: " + this.soNgayCong);
        Console.WriteLine("tong luong: " + this.tinhLuong());
    }
}

class Program4
{
    // test ct
    static void Main(string[] args)
    {
        // tao dt
        NhanVien nv = new NhanVien("Pham Tien Dat", "NV01", 2456390, 27);

        // goi pt in tt
        nv.hienThiThongTin();
    }
}