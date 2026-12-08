using System;

class SinhVien
{
    // tt
    public string hoTen;
    public string maSV;
    public double diemToan;
    public double diemVan;

    // mac dinh
    public SinhVien()
    {
        this.hoTen = "";
        this.maSV = "";
        this.diemToan = 0;
        this.diemVan = 0;
    }

    //  co tham so
    public SinhVien(string hoTen, string maSV, double diemToan, double diemVan)
    {
        this.hoTen = hoTen;
        this.maSV = maSV;
        this.diemToan = diemToan;
        this.diemVan = diemVan;
    }

    // pt tinh dtb
    public double tinhDiemTrungBinh()
    {
        return (this.diemToan + this.diemVan) / 2;
    }

    // pt in tt
    public void hienThiThongTin()
    {
        Console.WriteLine("ma sv: " + this.maSV);
        Console.WriteLine("ho ten: " + this.hoTen);
        Console.WriteLine("diem toan: " + this.diemToan);
        Console.WriteLine("diem van: " + this.diemVan);
        Console.WriteLine("dtb: " + this.tinhDiemTrungBinh());
    }
}

class Program3
{
    // test ct
    static void Main(string[] args)
    {
        // tao dt 
        SinhVien sv = new SinhVien("Pham Tien Dat", "SV01", 8.5, 7.5);

        // goi pt in tt
        sv.hienThiThongTin();
    }
}