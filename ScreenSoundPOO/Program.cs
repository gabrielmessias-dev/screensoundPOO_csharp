Banda forfun = new Banda("Forfun");

Album albumForfun = new Album("TDG");

Musica musica1 = new Musica(forfun, "Hidroponica")
{
    Duracao = 240,
    Disponivel = true
};

Musica musica2 = new Musica(forfun, "Costa Verde")
{
    Duracao = 180,
    Disponivel = false
};

albumForfun.AdicionarMusica(musica1);
albumForfun.AdicionarMusica(musica2);
forfun.AdicionarAlbum(albumForfun);

musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();
forfun.AdicionarAlbum(albumForfun);
forfun.ExibirDiscografia();
