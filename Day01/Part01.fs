module Day01.Part01

let solution =
    System.IO.File.ReadLines(__SOURCE_DIRECTORY__ + "/input01.txt")
    |> Seq.countBy id
    |> Seq.sortByDescending snd
    |> Seq.take 3
    |> Seq.map (fst >> int)
    |> Seq.fold (*) 1
