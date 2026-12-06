#!/bin/sh
# usage: ./scripts/addvar.sh "新项目"
# ./alias_new.tsv: please edite ./scripts/alias.tsv to a new one.

set -eu
[ -z "$1" ] && echo "Please enter a new key" && exit 1
newkey=$1;
map="./alias_new.tsv";
src="./languages.xml";
bak="./languages_bak.xml";
out="./languages_new.xml";

if [ ! -f "$map" ]; then
    echo "Error: File $map does not exist."
    echo "Please edite ./scripts/alias.tsv to create one."
    exit 1
fi

sed -i 's/^\([^[:space:]]*\)[[:space:]]/\1\t/' $map

awk -F'\t' -v KEY="$newkey" '
FNR==NR { m[$1]=$2; next }
{
  if (match($0, /short="[^"]+"/)) code = substr($0, RSTART+7, RLENGTH-8)
  if ($0 ~ /<\/lang>/) {
    a = m[code]
    if (a == "") { printf "no alias for [%s]\n", code > "/dev/stderr"; exit 1 }
    gsub(/&/,  "\\&amp;", a)
    gsub(/</,  "\\&lt;",  a)
    gsub(/>/,  "\\&gt;",  a)
    printf "    <var key=\"%s\" alias=\"%s\"/>\n", KEY, a
  }
  print
}' "$map" "$src" > "$out"

if [ -f "$out" ]; then
    mv -f $src $bak
    mv -f $out $src
fi