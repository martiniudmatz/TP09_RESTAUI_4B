using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RestaUI : MonoBehaviour
{
       public TMP_InputField Input_num1;
       public TMP_InputField Input_num2;
       public TextMeshProUGUI txt_resultado;

    // Start is called before the first frame update
    void Start()
    {
        
    }

   public void ShowNumMinus(){

     int num1 = int.Parse(Input_num1.text);
     int num2 = int.Parse(Input_num2.text);
     txt_resultado.text = (num1 - num2).ToString();
     int resultado = num1 - num2;
      if (resultado < 0)
    {
        txt_resultado.text = "Error";
    }
    else
    {
        txt_resultado.text = resultado.ToString();
    }

   }
}
