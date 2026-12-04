open System.IO

let waypoints = 
    "roygbv"
    |> Seq.mapi (fun index char -> char, index + 1)
    |> Map.ofSeq

let distances = "input.txt" |> File.ReadAllText |> Seq.toArray

let getValue f s =
    if s > f then s - f
    else 6 - (f - s)

let calculateValue (total,current) next = 
    let currentPos = waypoints[current]
    let currentNext = waypoints[next]
    let value = getValue currentPos currentNext
    (total + value, next)

let part1 = 
    distances 
    |> Seq.fold calculateValue (0,'r') 
    |> fst

let sortCharacters input =
    let orderMap = 
        "rvbgyo" 
        |> Seq.mapi (fun index char -> char, index) 
        |> Map.ofSeq
    input |> Seq.sortBy (fun c -> orderMap[c]) 

let part2 = 
    distances 
    |> sortCharacters 
    |> Seq.fold calculateValue (0,'r') 
    |> fst

printfn "%d" part1
printfn "%d" part2