using System;
using TMPro;
using UnityEngine;

public class PlayerName : MonoBehaviour
{
    private static string[] alphabet = {"A","B","C","D","E","F","G","H","I","J","K","L","M",
                                        "N","O","P","Q","R","S","T","U","V","W","X","Y","Z"};
    
    public string PlayerNameString => $"{firstLetter.text}{secondLetter.text}{thirdLetter.text}";

    [SerializeField] private TextMeshProUGUI firstLetter;
    [SerializeField] private TextMeshProUGUI secondLetter;
    [SerializeField] private TextMeshProUGUI thirdLetter;

    private int firstLetterIndex = 0;
    private int secondLetterIndex = 0;
    private int thirdLetterIndex = 0;

    public void FirstLetterUp()
    {
        firstLetterIndex++;
        if (firstLetterIndex >= alphabet.Length)
        {
            firstLetterIndex = 0;
        }
        
        firstLetter.text = alphabet[firstLetterIndex];
    }

    public void FirstLetterDown()
    {
        firstLetterIndex--;
        if (firstLetterIndex < 0)
        {
            firstLetterIndex = alphabet.Length - 1;
        }
        
        firstLetter.text = alphabet[firstLetterIndex];
    }

    public void SecondLetterUp()
    {
        secondLetterIndex++;
        if (secondLetterIndex >= alphabet.Length)
        {
            secondLetterIndex = 0;
        }

        secondLetter.text = alphabet[secondLetterIndex];
    }

    public void SecondLetterDown()
    {
        secondLetterIndex--;
        if (secondLetterIndex < 0)
        {
            secondLetterIndex = alphabet.Length - 1;
        }
        
        secondLetter.text = alphabet[secondLetterIndex];
    }

    public void ThirdLetterUp()
    {
        thirdLetterIndex++;
        if (thirdLetterIndex >= alphabet.Length)
        {
            thirdLetterIndex = 0;
        }

        thirdLetter.text = alphabet[thirdLetterIndex];
    }

    public void ThirdLetterDown()
    {
        thirdLetterIndex--;
        if (thirdLetterIndex < 0)
        {
            thirdLetterIndex = alphabet.Length - 1;
        }
        
        thirdLetter.text = alphabet[thirdLetterIndex];
    }
}
