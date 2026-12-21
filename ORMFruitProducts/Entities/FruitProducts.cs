using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransflowerFruitProducts.Entities;


[Table ("FruitProducts")]

public class Product
{
    [Key]
    [Column ("p_id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PId {get;set;}

    [Column ("pname")]
    public string? PName {get;set;}

    [Column ("description")]
    public string? PDescription {get;set;}

    [Column ("stock")]
    public int Stock {get;set;}

    [Column ("price")]
    public int Price {get;set;}
}