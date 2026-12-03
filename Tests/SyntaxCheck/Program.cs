using System;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var files=Directory.GetFiles("Assets","*.cs",SearchOption.AllDirectories);
if(files.Length<6)throw new Exception("Expected at least six Unity source scripts.");
var options=CSharpParseOptions.Default.WithPreprocessorSymbols("UNITY_EDITOR");
var errors=0;
foreach(var file in files){
    var tree=CSharpSyntaxTree.ParseText(File.ReadAllText(file),options,path:file);
    var issues=tree.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();
    foreach(var issue in issues){Console.Error.WriteLine(issue);errors++;}
    Console.WriteLine((issues.Length==0?"PASS ":"FAIL ")+file);
}
Console.WriteLine("Unity C# syntax files checked: "+files.Length+"; syntax errors: "+errors);
if(errors>0)Environment.Exit(1);
