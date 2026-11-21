
using System;

public class Endereco
{
    private string _rua;
    private string _cidade;
    private string _estado;
    private string _pais;

    public Endereco(string rua, string cidade, string estado, string pais)
    {
        _rua = rua;
        _cidade = cidade;
        _estado = estado;
        _pais = pais;
    }

    public bool MoraNosEUA()
    {
        return _pais.Trim().Equals(
            "USA",
            StringComparison.OrdinalIgnoreCase
        ) || _pais.Trim().Equals(
            "Estados Unidos",
            StringComparison.OrdinalIgnoreCase
        );
    }

    public string ObterEnderecoCompleto()
    {
        return $"{_rua}\n{_cidade}, {_estado}\n{_pais}";
    }
}
