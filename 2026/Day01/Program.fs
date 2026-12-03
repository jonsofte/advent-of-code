open System.IO

let containers = "input.txt" |> File.ReadAllLines |> Seq.map int 

let getTopThree sortFunction containers =
    containers
    |> Seq.countBy id
    |> sortFunction snd
    |> Seq.truncate 3
    |> Seq.map fst

let part1 = containers |> getTopThree Seq.sortByDescending |> Seq.fold (*) 1
let part2 = containers |> getTopThree Seq.sortBy |> Seq.fold (*) 1

printfn "%d" part1
printfn "%d" part2