using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BronzeUnit : Unit
{
    public override void Initialize(string filename,int count)
    {
        data = CSVReader.Read(filename);

        name = (string)data[count]["name"];
        health = System.Convert.ToInt32(data[count]["health"]);
        attack = System.Convert.ToInt32(data[count]["attack"]);
    }

    protected override void Movement()
    {
        // transform.position += transform.position + Vector3.forward * Time.deltaTime;
        Debug.Log("¿Ãµø");
    }
}
