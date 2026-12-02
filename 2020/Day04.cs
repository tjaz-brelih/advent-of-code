#!/usr/bin/env dotnet
#:project ../common/common.csproj
#:include Day04/**/*.cs

using Common;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

using Day04.Models;


using var file = Helpers.OpenInput();

Dictionary<string, string> data = new();

List<Passport?> passports = new();


while (file.ReadLine() is string line)
{
    if (line.Length == 0)
    {
        if (Passport.ContainsRequiredProperties(data))
        {
            passports.Add(Passport.FromDictionary(data));
        }

        data.Clear();
        continue;
    }


    foreach (var token in line.Split(' '))
    {
        var keyValue = token.Split(':');
        data[keyValue[0]] = keyValue[1];
    }
}

if (Passport.ContainsRequiredProperties(data))
{
    passports.Add(Passport.FromDictionary(data));
}


Console.WriteLine(passports.Count);

Console.WriteLine(passports.Where(p => p is not null).Count(p => p!.IsValid));
