module Day02.Part02

let inline modE a b = ((a % b) + b) % b

let PATTERN = "roygbv"

let idx (c: char) = if PATTERN.IndexOf(c) > 0 then PATTERN.IndexOf(c) else PATTERN.Length

let dist (pos: char) (target: char) =
    let d = modE (PATTERN.IndexOf(target) - PATTERN.IndexOf(pos)) PATTERN.Length 
    if d > 0 then d else PATTERN.Length

let solution =
  System.IO.File.ReadAllText(__SOURCE_DIRECTORY__ + "/input01.txt")
  |> Seq.map (fun c -> (c, (idx c)))
  |> Seq.sortByDescending snd
  |> Seq.map fst
  |> Seq.fold (fun (acc, p) t -> (acc + (dist p t), t)) (0, 'r')
  |> fst
