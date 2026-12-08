using System;

class SinhVien
{
    // tt
    public string hoTen;
    public string maSV;
    public double diemToan;
    public double diemVan;

    //
    public SinhVien(string hoTen, string maSV, double diemToan, double diemVan)
    {
        this.hoTen = hoTen;
        this.maSV = maSV;
        this.diemToan = diemToan;
        this.diemVan = diemVan;
    }

    // tinh dtb
    public double tinhDiemTrungBinh()
    {
        return (this.diemToan + this.diemVan) / 2;
    }

    // in tt
    public void hienThiThongTin()
    {
        Console.WriteLine("ma sv: " + this.maSV);
        Console.WriteLine("ho ten: " + this.hoTen);
        Console.WriteLine("diem toan: " + this.diemToan);
        Console.WriteLine("diem van: " + this.diemVan);
        Console.WriteLine("dtb: " + this.tinhDiemTrungBinh());
    }
}

class Program2
{
    // test ct
    static void Main(string[] args)
    {
        // tao dt
        SinhVien sv = new SinhVien("Leonardo da Vinci", "HS01", 10 , 10);

        // goi pt in tt
        sv.hienThiThongTin();
    }
}