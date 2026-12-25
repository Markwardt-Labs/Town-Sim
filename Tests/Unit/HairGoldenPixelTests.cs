namespace Markwardt.TownSim;

/// <summary>Tests that every hairstyle and beard that existed before the hair pieces were added, in each of its old combinations, is painted pixel for pixel as it was, standing and walking. When a drawing is changed on purpose, HAIR_GOLDEN names a file that the present hashes are written to instead, to replace the ones here.</summary>
internal sealed class HairGoldenPixelTests(Node testScene) : TestClass(testScene)
{
    // Hairstyle, its old choices, body type, then the start of a hash of the standing and of the walking pixels, in hair colour 3 with accent 7; beards are "b", beard, body type, hash.
    private readonly string[] looks =
    [
        "0||0|EBA02051B8A8F77655594FBA",
        "0||1|55CEA3A4C1A2E7246A4D1A97",
        "1||0|9398D51B64FB9A6B0AD3AA02",
        "1||1|22634CCFA1B3F594C355E385",
        "1|1|0|6A824706D5DB46B30C2F745F",
        "1|1|1|7305FECDBD351F7134DB5B47",
        "2||0|3BF6FC819BC086979EA0A69E",
        "2||1|EB856B5FEC9A581F698B193B",
        "2|1|0|1CD20224190FD034ADBC7CCD",
        "2|1|1|32F4C954A065441E46018445",
        "3||0|13A2B11D520278DF1513132A",
        "3||1|A47AF5989325A3121389085D",
        "3|01|0|8CA7D329FBC29E6BD798F305",
        "3|01|1|A2D5069B9D6DE981E1D4C6FC",
        "3|1|0|F52DD3DB1BD5AD1E55B1CF2C",
        "3|1|1|5F2E5E5B558A5F3B0E82E116",
        "3|11|0|2A2681D60ADE702E096262EE",
        "3|11|1|AA04334798DD91BE4C2D4A4B",
        "4||0|EA62960D691E992B0BDC39F4",
        "4||1|CEFD43F61887FA22C76F608E",
        "4|1|0|41476380C734C9FA10A9B066",
        "4|1|1|3420B84E19E35C44BC295780",
        "4|2|0|0972950D1E375E29F15678AE",
        "4|2|1|928717644032DD74A55C95B5",
        "5||0|C59AFEF19786DCB4F1A6BBE7",
        "5||1|6F872FF2C56E816225FEFF5D",
        "5|1|0|6026988F5E8E6B3C61EB60A4",
        "5|1|1|FFE12DD5671573BDCDDA869A",
        "6||0|D1BADD9D5CAB313E2433578E",
        "6||1|42A5C20984F83809A8AB5EC5",
        "7||0|FFD95503728154831C704F28",
        "7||1|710FCF3857312A175A8DEEFC",
        "7|1|0|0B6A1551DC6DA9E22CE02629",
        "7|1|1|6F45F4167149E9771AF732DF",
        "8||0|9A809C8F8CD6E1CE04CA98A6",
        "8||1|2FC62C8A43311BF950291AED",
        "8|1|0|1ACDA7593AE3C8ABCA3F7170",
        "8|1|1|817AC1B3052AE134BD841CAE",
        "9||0|162ED88D286083DAAACCE233",
        "9||1|8DC12DADB3429797E7988BD6",
        "9|1|0|FB7DB9A90958DCEF68DC5195",
        "9|1|1|030068048B7351D002BA8BD3",
        "9|2|0|AB313B594ACEADBAE1A764CA",
        "9|2|1|341EAAF18143811D8FA32AC6",
        "9|3|0|ACB09EC2BBB7F5A8DFFDB69F",
        "9|3|1|7C08CEDDB174607C3A26141F",
        "10||0|9C5699C65FE211088E185BFE",
        "10||1|699AE22BB95C9E665A6733F0",
        "10|1|0|617F94E38C0C1695583B4775",
        "10|1|1|496771E7BD62CDA425B75987",
        "10|2|0|319F6DC8B51D8014D4663356",
        "10|2|1|46142A579479EB3FC0EE49B4",
        "10|3|0|4AD6B329DF96FC87613ED5B5",
        "10|3|1|E9954BC1127F8672F2210F29",
        "11||0|66D253D4F71047D10054564A",
        "11||1|77632AF58657B8FB3B897564",
        "11|1|0|96A1E6C24F608756703EC6A3",
        "11|1|1|827C94B78ED64F30765179C8",
        "11|2|0|8C56D9071DE49A1B7F336AD9",
        "11|2|1|7E32AC8D3F9D34674B1B23C0",
        "11|3|0|EA88A4B67D9DF2B6DEC9926D",
        "11|3|1|CECFE47C3AD250BB30DC2AD2",
        "12||0|E77A71A489DEC51CD7087C8A",
        "12||1|9F76DA077583F0C1AA07BD3A",
        "12|1|0|A92B16AA28C1E47E92600767",
        "12|1|1|9C290F11EAB7DBDF8A6AB54F",
        "12|2|0|FD9EB647D3ACC5BA3B33AA7C",
        "12|2|1|AC2A35CB8C52A8B43A7A5F75",
        "13||0|8D60B411F281BAC51A93DC14",
        "13||1|E6DF7A488852EA27314A188C",
        "13|1|0|C644D792833D2374D278389C",
        "13|1|1|46987C9F88E7B7E44DA739DB",
        "14||0|51D7D9EFF868A52EFDB4D5BD",
        "14||1|FF4EC82DE304ED75B0471FCE",
        "14|1|0|1D1E12CB697552D6262B0B4D",
        "14|1|1|0D5384601EC2FDEC6186EF1B",
        "15||0|32F904309B7ECB07EE9B50D9",
        "15||1|AF834E36E19E52B5DD7C36A1",
        "15|1|0|705A4DD1C4E3CAF392509D4A",
        "15|1|1|E62542D68A6F29B8A9BC5583",
        "16||0|443AD1D1247C5E85CD9F9517",
        "16||1|88D30AAA5F01F656A5A7DE2A",
        "16|1|0|E3E1A5349C86C8E41781601D",
        "16|1|1|F1014D9A8785127BDC91AAB2",
        "17||0|A7F0C07F50DAB7C78ACA5DC1",
        "17||1|4F0E9FB700EBF649AED5ADE6",
        "17|1|0|0E0202DC69363FAFA34754FE",
        "17|1|1|C64D9884A4E2DA54BFAB063C",
        "17|2|0|11955415D987A27B06F82719",
        "17|2|1|CE6515134F3D5814D4E61528",
        "18||0|1E660F17CEA71D8C55E70A84",
        "18||1|F44AFC8A98FD13F0AFC1CFE1",
        "18|1|0|5F45C822062A10C55DF11D9B",
        "18|1|1|E2EB1B9205BDBF0A0272F313",
        "18|2|0|91A3546CB8A1582E3DF7AECD",
        "18|2|1|8959B797C243F450821BC35F",
        "18|3|0|D88142D2B864BA3575F0DB46",
        "18|3|1|0DA69110AB93CC211F9A0996",
        "19||0|F3A2F18BFA39F18A2E44C446",
        "19||1|EAD7E2C2CF4E5F5BA0215D8D",
        "19|1|0|C75FEC94A5B31666383AD2A1",
        "19|1|1|47021FF24B560A4F0B069C6B",
        "20||0|E8624E68972391D4AAF565FD",
        "20||1|24B128F338432C07B733AFBB",
        "20|1|0|95224C5D70A781FADB00D082",
        "20|1|1|DAF7B3F4F3865E56DDB97931",
        "21||0|0082F712D7254FDEF6DB9D03",
        "21||1|18F6A6E56D380069565FF5FF",
        "21|1|0|3D82DA4097576638C24EBB66",
        "21|1|1|691F4D88B2E2E01E505D5D77",
        "21|2|0|A0474C07E7DADB35C8EDB51C",
        "21|2|1|ABD518EEA08840D1F7298A10",
        "22||0|6774665C6BEEB601C16265FE",
        "22||1|69E8EEAB684CADC344DC6A90",
        "22|1|0|2435B7557D1450164056BE9B",
        "22|1|1|CE4C4DC5B9B6E3A489D30473",
        "b0|0|BFD99BE4739995C03DE2B888",
        "b0|1|D3765BFFE5DECC84B3E9B073",
        "b1|0|89BB735CED90020387379A9D",
        "b1|1|01F500ADA08CAC209B6E48F4",
        "b2|0|31403CBC90438A7DE9575503",
        "b2|1|936737B5A29D4E731EF12106",
        "b3|0|5C8B079CD9EDF283AA62FD65",
        "b3|1|C6179EB98C131E94DCC0A981",
        "b4|0|26A109217AED6927EB0BA197",
        "b4|1|CF05E2EB499E42E1BE408E79"
    ];

    private readonly CharacterPainter painter = new();
    private readonly string rewritten = System.Environment.GetEnvironmentVariable("HAIR_GOLDEN") ?? "";

    /// <summary>The old looks paint to the same hashes.</summary>
    [Test]
    public void TheOldLooksAreUnchanged()
    {
        List<string> changed = [];
        List<string> present = [];

        foreach (string line in looks)
        {
            string[] parts = line.Split('|');
            Appearance look = parts[0].StartsWith('b')
                ? new Appearance { Body = (BodyType)int.Parse(parts[1]), Hair = 2, Beard = int.Parse(parts[0][1..]) }
                : new Appearance { Body = (BodyType)int.Parse(parts[2]), Hair = int.Parse(parts[0]), HairChoices = new Choices(parts[1]), HairColor = 3, HairAccent = 7 };
            string hash = Hash(look);
            present.Add($"{line[..(line.LastIndexOf('|') + 1)]}{hash}");

            if (hash != parts[^1])
            {
                changed.Add(line);
            }
        }

        if (rewritten.Length > 0)
        {
            File.WriteAllLines(rewritten, present);
            return;
        }

        changed.ShouldBeEmpty();
    }

    private string Hash(Appearance look)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(painter.Paint(look, "idle").Pixels))[..12] + Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(painter.Paint(look, "walk").Pixels))[..12];
}
