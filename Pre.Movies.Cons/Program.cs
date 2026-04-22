// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using Pre.Movies.Cons.Extensions;
using Pre.Movies.Cons.Models;
using Pre.Movies.Core;
using Pre.Movies.Core.Data;
using Pre.Movies.Core.Entities;
using System.Diagnostics.Contracts;
using System.Globalization;

Console.WriteLine("Get the movies");

using var applicationDbContext = new ApplicationDbContext();
//drop the database
await applicationDbContext.Database.EnsureDeletedAsync();
//create the database
await applicationDbContext.Database.EnsureCreatedAsync();
//get the movies as a queryable object => query naar DB zal pas uitgevoerd worden bij tolist,foreach, firstordefault,groupby, etc...
var movies =  applicationDbContext.Movies.AsQueryable();
int[] numbersOddLength =  { 0, 8, 3 };
int[] numbersEvenLength = { 2, 1, 4, 5 };
PrintLines();
Console.WriteLine("Take middle odds:");
Console.WriteLine("Take middle evens");
PrintLines();
Console.WriteLine("Take middle odds:");
PrintLines();
Console.WriteLine("Take middle evens:");

PrintLines();
Console.WriteLine("Median: ");
PrintLines();
Console.WriteLine("Get even numbers: ");

PrintLines();
Console.WriteLine("Average box office thrillers:");
PrintLines();
Console.WriteLine("MapToMovieInfoModel: ");
PrintLines();
Console.WriteLine("MapToMovieInfoModels: ");
PrintLines();
Console.WriteLine("End of program");

//helper methods

static void PrintMovieInfoModel(MovieInfoModel movieInfoModel)
{
    Console.WriteLine($"Id: {movieInfoModel.Id}");
    Console.WriteLine($"Title: {movieInfoModel.Title}");
    Console.WriteLine($"Year: {movieInfoModel.Year}");
    Console.WriteLine($"Genres: {movieInfoModel.Genres}");
    Console.WriteLine($"Oscars: {movieInfoModel.Oscars}");
}
static void PrintMovieInfoModels(IEnumerable<MovieInfoModel> movieInfoModels)
{
    foreach(var movieInfoModel in movieInfoModels)
    {
        PrintMovieInfoModel(movieInfoModel);
    }
}
void PrintLines()
{
    Console.WriteLine("----------------------------------");
}


