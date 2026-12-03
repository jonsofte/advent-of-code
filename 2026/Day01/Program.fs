open System.IO

let containers = "input.txt" |> File.ReadAllLines |> Seq.map int 

let getTopThree sortFunction containers =
    containers
    |> Seq.countBy id
    |> sortFunction snd
    |> Seq.truncate 3
    |> Seq.map fst

let part1 = containers |> getTopThree Seq.sortByDescending |> Seq.reduce (*)
let part2 = containers |> getTopThree Seq.sortBy |> Seq.reduce (*)

printfn "%d" part1
printfn "%d" part2