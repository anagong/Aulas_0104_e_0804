using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class MovimentController : NetworkBehaviour
{
    public CharacterController characterController;
    public float velocidade = 5f;
    public Animator animator;
    public int points = 0;

    [Networked] public int Score { get; set; }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_AddScore(int points)
    {
        Score += points;
    }

    public void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    public override void FixedUpdateNetwork()
    {
        if (HasStateAuthority)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 direcao = new Vector3(horizontal, 0, vertical);

            if (direcao.magnitude > 0.1f)
            {
                #region 1º forma de movimentação
                //characterController.Move(direcao * velocidade * Runner.DeltaTime); //movimento do personagem
                //transform.rotation = Quaternion.LookRotation(direcao); //rotacao do personagem
                #endregion

                #region 2º forma de movimentação

                //movimento
                characterController.Move(transform.forward * vertical * velocidade * Runner.DeltaTime);
                //rotacao
                float velocidadeRotacao = velocidade;
                transform.Rotate(new Vector3(0, horizontal * velocidadeRotacao * Runner.DeltaTime, 0));

                #endregion

                // animação do personagem
                animator.SetBool("podeAndar", true);
            }

            else
            {
                animator.SetBool("podeAndar", false);

            }

        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            Destroy(other.gameObject);
            points++;
            Debug.Log("Pontuação: " + points);
        }
    }

}
