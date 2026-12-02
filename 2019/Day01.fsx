open System.IO

let inputPath = Path.Combine(__SOURCE_DIRECTORY__, "Day01.input.txt")

let rec readlines (filepath: string) = seq {
    use sr = new StreamReader (filepath)
    while not sr.EndOfStream do
        yield sr.ReadLine ()
}



let calculateFuel mass =
    (mass / 3) - 2

let rec calculateFuelFuel mass =
    match mass |> calculateFuel with
    | x when x > 0 -> x + (x |> calculateFuelFuel)
    | _ -> 0


let input = readlines inputPath
let fuelPerModules = input |> Seq.map int |> Seq.map calculateFuel

let modulesFuel = fuelPerModules |> Seq.sum
modulesFuel |> printfn "%d"

let totalModulesFuelFold = fuelPerModules |> Seq.fold (fun acc el -> acc + (el |> calculateFuelFuel)) 0 
(totalModulesFuelFold + modulesFuel) |> printfn "%d"
