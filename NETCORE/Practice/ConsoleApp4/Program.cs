// See https://aka.ms/new-console-template for more information
using System;
using System.Numerics;

Int64 IdtoInt(string id, out Int64 pharmacyNumber)
{
    const string IDChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    // the length of the above string
    const int IDCharLen = 62;
    var output = 0;
    pharmacyNumber = 0;
    if (Int64.TryParse(id.Substring(0,5), out pharmacyNumber) )
    {
        for (int i = 6; i <= 11; i++)
        {
            var iPOS = IDChars.IndexOf(id[i]);
            if(iPOS == -1 )
            {
                return output;
            } else
            {
                output = IDCharLen * output + iPOS;
            }
        }
    }

    return output;
}

Int64 IDToCombinedInt64(string id) {
    Int64 pharmacyNumber = 0;
    var ID = IdtoInt(id, out pharmacyNumber);
    var PMNumberElement = pharmacyNumber;
    PMNumberElement = PMNumberElement << (sizeof(Int32) * 8);
    ID = PMNumberElement + ID;
    return ID;
}

Console.WriteLine(IDToCombinedInt64("12345-0000AB"));
Console.ReadKey();
