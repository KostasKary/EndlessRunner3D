using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateSections : MonoBehaviour
{
    public GameObject[] sections;
    public float zPos;
    public bool creatingSections=false;
    public int secNum;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (creatingSections==false)
        {
            creatingSections = true;
            StartCoroutine(GenerateSection());
        }
    }

    IEnumerator GenerateSection()
    {
        secNum = Random.Range(0, 3);
        Instantiate(sections[secNum], new Vector3(0, -12, zPos), Quaternion.identity);
        zPos += 20;
        yield return new WaitForSeconds(2);
        creatingSections = false;
    }
}