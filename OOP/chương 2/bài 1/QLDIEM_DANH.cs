using System;
using System.Collections.Generic;

class DiemDanh
{
    // tt
    public string ngayDiemDanh;
    public List<string> danhSachHocSinh;
    public List<string> dsLop; // ds tong lop de kt vang

   //
    public DiemDanh(string ngayDiemDanh, List<string> dsLop)
    {
        this.ngayDiemDanh = ngayDiemDanh;
        this.dsLop = dsLop;
        this.danhSachHocSinh = new List<string>();
    }

    // them hs
    public void themHocSinh(string hocSinh)
    {
        this.danhSachHocSinh.Add(hocSinh);
    }

    // kt sv vang
    public List<string> kiemTraVangMat()
    {
        List<string> dsVang = new List<string>();
        foreach (string hs in this.dsLop)
        {
            if (!this.danhSachHocSinh.Contains(hs))
            {
                dsVang.Add(hs);
            }
        }
        return dsVang;
    }

    // in ds
    public void hienThiDanhSach()
    {
        Console.WriteLine("ngay diem danh: " + this.ngayDiemDanh);
        Console.WriteLine("ds hs tham gia: " + string.Join(", ", this.danhSachHocSinh));
    }


    // test ct
    static void Main(string[] args)
    {
        // tao ds tong lop
        List<string> dsLop = new List<string> { "PAHN", "TEIN", "DTA" };

        // tao dt
        DiemDanh dd = new DiemDanh("10/11/2026", dsLop);

        // goi pt them hs
        dd.themHocSinh("DTA");
        dd.themHocSinh("PAHN");

        // goi pt in ds
        dd.hienThiDanhSach();

        // goi pt kt vang
        Console.WriteLine("ds hs vang mat: " + string.Join(", ", dd.kiemTraVangMat()));
    }
}