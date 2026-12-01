#!/bin/bash
# Usage: ./launch.sh <year> <day> <task>    e.g. ./launch.sh 2026 01 1
if [ $# -ne 3 ]; then
    echo "Usage: $0 <year> <day> <task>   (e.g. $0 2026 01 1)"
    exit 1
fi

dir="./$1/Day$2/Task$3"

if [ ! -d "./$1/Day$2" ]; then
    echo "This day ($1/Day$2) does not exist."
elif [ ! -d "$dir" ]; then
    echo "Couldn't find task $3."
elif [ -f "$dir/main.cs" ]; then
    dotnet run "$dir/main.cs"
elif [ -f "$dir/main.luau" ]; then
    luau "$dir/main.luau"
elif [ -f "$dir/main.lua" ]; then
    lua "$dir/main.lua"
elif [ -f "$dir/main.py" ]; then
    python3 "$dir/main.py"
else
    echo "Nothing to execute."
fi
