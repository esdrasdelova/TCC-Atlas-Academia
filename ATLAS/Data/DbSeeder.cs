using ATLAS.Models.Entities;
using ATLAS.Models.Enums;
using ATLAS.Services;

namespace ATLAS.Data;

/// <summary>
/// Popula o banco com dados iniciais na primeira execução: catálogo de
/// exercícios, personal, alunos e treinos de exemplo — mantendo a mesma
/// nomenclatura dos dados demonstrativos já exibidos nas telas.
/// </summary>
public static class DbSeeder
{
    /// <summary>Senha inicial das contas criadas pelo seed (troca futura no perfil).</summary>
    public const string SenhaPadrao = "123456";

    /// <summary>Marcador usado antes da autenticação existir — corrigido no startup.</summary>
    public const string SenhaPlaceholderAntigo = "hash-pendente-etapa-de-login";

    private sealed record ExercicioCatalogo(
        string Nome, string GrupoMuscular, string? Descricao, string? Instrucoes);

    /// <summary>
    /// Catálogo completo de exercícios da academia. É a fonte única usada tanto
    /// no primeiro seed quanto na sincronização de bancos já existentes
    /// (SincronizarCatalogoExercicios), para que o personal sempre tenha opções
    /// ao montar a ficha e o aluno veja o mesmo catálogo na aba de exercícios.
    /// </summary>
    private static readonly ExercicioCatalogo[] CatalogoExercicios =
    [
        // Peito
        new("Supino reto com barra", "Peito", "Exercício base para o peitoral.",
            "Deite no banco com os pés firmes no chão e as escápulas retraídas. Desça a barra controlando até a linha do peito e empurre até quase estender os cotovelos."),
        new("Supino inclinado com halteres", "Peito", "Prioriza a porção superior do peitoral.",
            "Banco inclinado entre 30° e 45°. Desça os halteres ao lado do peito e empurre para cima, mantendo os punhos firmes."),
        new("Crucifixo na máquina", "Peito", "Isola o peitoral com trajetória guiada.",
            "Ajuste o assento com as alças na linha do peito. Abra os braços com leve flexão dos cotovelos e retorne apertando o peitoral."),
        new("Supino reto com halteres", "Peito", "Versão com halteres que exige mais estabilização.",
            "Desça os halteres ao lado do peito com os cotovelos a cerca de 45° do tronco e empurre para cima sem bater um halter no outro."),
        new("Supino inclinado com barra", "Peito", "Foco no peitoral superior com carga progressiva.",
            "No banco inclinado, segure a barra pouco além da largura dos ombros, desça ao peito e empurre até a extensão dos cotovelos."),
        new("Supino declinado com barra", "Peito", "Ênfase na porção inferior do peitoral.",
            "No banco declinado, desça a barra até a parte baixa do peito e empurre para cima mantendo os ombros estáveis."),
        new("Crucifixo reto com halteres", "Peito", "Alonga e isola as fibras do peitoral.",
            "Deitado no banco, abra os braços com cotovelos levemente flexionados até sentir o alongamento e retorne apertando o peito."),
        new("Crossover na polia", "Peito", "Trabalha o peitoral em diferentes ângulos.",
            "Com as polias altas ou na linha do peito, cruze os cabos à frente do corpo e retorne controlando o movimento."),
        new("Flexão de braço", "Peito", "Exercício com peso corporal para peito e tríceps.",
            "Mãos pouco além da largura dos ombros, corpo alinhado. Desça o peito próximo ao chão e empurre sem deixar o quadril cair."),

        // Costas
        new("Puxada frontal", "Costas", "Amplitude para a largura das costas.",
            "Segure a barra com pegada aberta, puxe até a parte alta do peito levando os cotovelos para baixo e retorne controlando."),
        new("Remada baixa no cabo", "Costas", "Foco na espessura das costas.",
            "Sentado com os pés apoiados, puxe o triângulo em direção ao abdômen, junte as escápulas e retorne sem perder a postura."),
        new("Remada unilateral com halter", "Costas", "Corrige assimetrias entre os lados.",
            "Apoie uma mão no banco, mantenha a coluna neutra e puxe o halter em direção ao quadril, levando o cotovelo para trás."),
        new("Puxada supinada", "Costas", "Pegada supinada que recruta mais o bíceps.",
            "Segure a barra com palmas voltadas para você, puxe até o peito e desça controlando a extensão dos braços."),
        new("Remada curvada com barra", "Costas", "Exercício completo para a espessura das costas.",
            "Tronco inclinado com coluna neutra, puxe a barra em direção ao abdômen e retorne sem arredondar as costas."),
        new("Remada cavalinho", "Costas", "Remada com apoio de barra em T.",
            "Com o peito apoiado ou tronco inclinado, puxe a barra em direção ao abdômen e aperte as escápulas no topo."),
        new("Barra fixa", "Costas", "Peso corporal para força e largura das costas.",
            "Pendure-se na barra com pegada pronada e puxe até o queixo passar a barra, sem balançar o corpo."),
        new("Remada na máquina", "Costas", "Movimento guiado e seguro para as costas.",
            "Ajuste o peitoral no apoio, puxe as alças para trás juntando as escápulas e retorne controlando."),
        new("Pulldown com braços estendidos", "Costas", "Isola o grande dorsal com braços quase retos.",
            "Em pé diante da polia alta, mantenha os braços levemente flexionados e puxe a barra até as coxas usando as costas."),
        new("Extensão lombar no banco romano", "Costas", "Fortalece a lombar e o posterior da cadeia.",
            "No banco romano, desça o tronco com a coluna neutra e suba até a linha do corpo, sem hiperextender a lombar."),
        new("Encolhimento com halteres", "Costas", "Trabalha o trapézio superior.",
            "Segure os halteres ao lado do corpo e eleve os ombros em direção às orelhas, evitando girar o ombro."),

        // Pernas
        new("Agachamento livre", "Pernas", "Exercício principal para coxas e glúteos.",
            "Pés na largura dos ombros, desça o quadril como se sentasse mantendo os joelhos alinhados aos pés e o tronco firme."),
        new("Leg press 45°", "Pernas", "Carga alta com menor demanda de equilíbrio.",
            "Apoie os pés na plataforma na largura dos ombros, desça até cerca de 90° nos joelhos e empurre sem travar as pernas."),
        new("Cadeira extensora", "Pernas", "Isola o quadríceps.",
            "Ajuste o encosto e o rolo no tornozelo, estenda as pernas até quase a extensão total e desça controlando."),
        new("Mesa flexora", "Pernas", "Isola o posterior da coxa.",
            "Deitado, com o rolo acima do calcanhar, flexione os joelhos até perto dos glúteos e retorne devagar."),
        new("Panturrilha em pé", "Pernas", "Foco no gastrocnêmio.",
            "Com a ponta dos pés na plataforma, eleve os calcanhares o máximo possível e desça até alongar a panturrilha."),
        new("Agachamento hack", "Pernas", "Agachamento guiado com foco no quadríceps.",
            "Apoie as costas no encosto, desça o quadril controlando e empurre pelos pés sem tirar os calcanhares da plataforma."),
        new("Agachamento no Smith", "Pernas", "Barra guiada para maior estabilidade.",
            "Pés levemente à frente da barra, desça até o ângulo confortável e suba empurrando o chão com os pés."),
        new("Afundo com halteres", "Pernas", "Trabalha pernas e glúteos de forma unilateral.",
            "Dê um passo à frente, desça até os dois joelhos formarem cerca de 90° e volte empurrando com a perna da frente."),
        new("Passada caminhando", "Pernas", "Alterna pernas e exige equilíbrio.",
            "Caminhe dando passos largos, desça o joelho de trás próximo ao chão e mantenha o tronco ereto."),
        new("Cadeira flexora sentada", "Pernas", "Posterior de coxa com quadril flexionado.",
            "Sentado, com o rolo acima do calcanhar, flexione os joelhos até o limite confortável e retorne controlando."),
        new("Stiff com barra", "Pernas", "Alonga e fortalece o posterior da coxa.",
            "Com a barra nas mãos, empurre o quadril para trás mantendo os joelhos levemente flexionados e a coluna neutra."),
        new("Levantamento terra", "Pernas", "Exercício completo para posterior e lombar.",
            "Com a barra próxima às canelas, empurre o chão com as pernas e estenda o quadril mantendo a barra rente ao corpo."),
        new("Cadeira adutora", "Pernas", "Fortalece a parte interna das coxas.",
            "Sentado com os joelhos nos apoios, feche as pernas contra a resistência e retorne sem deixar o peso bater."),
        new("Panturrilha sentada", "Pernas", "Foco no sóleo, com joelhos flexionados.",
            "Sentado com o rolo sobre os joelhos, eleve os calcanhares e desça até alongar bem a panturrilha."),
        new("Panturrilha no leg press", "Pernas", "Variação de panturrilha com carga alta.",
            "Com a ponta dos pés na plataforma e joelhos quase estendidos, empurre a plataforma e retorne até alongar."),
        new("Agachamento sumô com halter", "Pernas", "Ênfase em glúteos e parte interna das coxas.",
            "Pés afastados e pontas voltadas para fora, segure o halter entre as pernas e desça o quadril mantendo o tronco ereto."),

        // Glúteos
        new("Elevação pélvica com barra", "Glúteos", "Exercício principal para os glúteos.",
            "Apoie as costas no banco e a barra no quadril, suba o quadril contraindo os glúteos e desça controlando."),
        new("Hip thrust na máquina", "Glúteos", "Extensão de quadril com trajetória guiada.",
            "Ajuste a máquina no quadril, empurre até a extensão do quadril e retorne sem perder a contração dos glúteos."),
        new("Cadeira abdutora", "Glúteos", "Trabalha o glúteo médio.",
            "Sentado com os joelhos nos apoios, abra as pernas contra a resistência e retorne devagar."),
        new("Glúteo na polia", "Glúteos", "Isola o glúteo com movimento de extensão.",
            "Com a caneleira na polia baixa, estenda a perna para trás mantendo o quadril firme e o tronco estável."),
        new("Abdução em pé com elástico", "Glúteos", "Ativa o glúteo médio com pouca carga.",
            "Com o elástico acima dos joelhos ou nos tornozelos, afaste uma perna lateralmente e retorne controlando."),
        new("Coice com caneleira", "Glúteos", "Fortalecimento do glúteo máximo.",
            "Em quatro apoios, eleve uma perna flexionada para cima sem arquear a lombar e desça devagar."),

        // Ombros
        new("Desenvolvimento com halteres", "Ombros", "Exercício base para os ombros.",
            "Sentado com o encosto elevado, empurre os halteres acima da cabeça e desça até a altura das orelhas."),
        new("Elevação lateral", "Ombros", "Isola a porção lateral do ombro.",
            "Com os halteres ao lado do corpo, eleve os braços até a linha dos ombros com leve flexão dos cotovelos."),
        new("Desenvolvimento militar com barra", "Ombros", "Força e massa para os ombros.",
            "Em pé ou sentado, empurre a barra acima da cabeça e desça controlada até a altura do queixo."),
        new("Desenvolvimento Arnold", "Ombros", "Variação que percorre vários ângulos.",
            "Comece com os halteres na frente do peito e gire os braços enquanto empurra para cima."),
        new("Elevação frontal com halteres", "Ombros", "Foco na porção anterior do ombro.",
            "Com os halteres à frente das coxas, eleve os braços até a linha dos ombros e desça controlando."),
        new("Elevação lateral na polia", "Ombros", "Tensão constante na porção lateral.",
            "Com a polia baixa, eleve o braço lateralmente até a linha do ombro e retorne sem deixar o peso baixar bruscamente."),
        new("Crucifixo inverso na máquina", "Ombros", "Trabalha o deltoide posterior.",
            "Sentado de frente para o apoio, abra os braços para trás com cotovelos levemente flexionados e retorne devagar."),
        new("Remada alta na polia", "Ombros", "Deltoides e trapézio em um só movimento.",
            "Puxe a barra em direção ao queixo levando os cotovelos para cima e retorne sem balançar o tronco."),
        new("Face pull", "Ombros", "Fortalece deltoide posterior e rotadores.",
            "Com a corda na polia alta, puxe em direção ao rosto abrindo as mãos e mantenha os cotovelos altos."),

        // Bíceps
        new("Rosca direta na barra", "Bíceps", "Exercício clássico para bíceps.",
            "Com os cotovelos junto ao tronco, flexione os braços até perto dos ombros e desça controlando."),
        new("Rosca alternada com halteres", "Bíceps", "Trabalha cada braço separadamente.",
            "Alterne os braços flexionando o cotovelo e girando a palma para cima no movimento de subida."),
        new("Rosca martelo", "Bíceps", "Recruta bíceps e braquial.",
            "Com os halteres na pegada neutra, flexione os cotovelos mantendo os punhos firmes e desça devagar."),
        new("Rosca concentrada", "Bíceps", "Isola o bíceps com apoio.",
            "Sentado, apoie o cotovelo na parte interna da coxa e flexione o braço até a contração máxima."),
        new("Rosca Scott", "Bíceps", "Bíceps com o braço apoiado no banco.",
            "Com o braço apoiado no banco Scott, flexione o cotovelo e desça até quase a extensão total."),
        new("Rosca na polia", "Bíceps", "Tensão contínua durante todo o movimento.",
            "Com a barra na polia baixa, flexione os cotovelos mantendo-os junto ao corpo e retorne controlando."),
        new("Rosca 21", "Bíceps", "Série dividida em três faixas de amplitude.",
            "Faça 7 repetições na metade inferior, 7 na metade superior e 7 completas, sem balançar o corpo."),

        // Tríceps
        new("Tríceps na polia", "Tríceps", "Isola o tríceps com tensão constante.",
            "Com os cotovelos junto ao tronco, empurre a barra para baixo até a extensão e retorne controlando."),
        new("Tríceps francês", "Tríceps", "Alonga a cabeça longa do tríceps.",
            "Com o halter ou barra acima da cabeça, flexione os cotovelos atrás da cabeça e estenda sem mover os braços."),
        new("Tríceps testa com barra", "Tríceps", "Foco na cabeça longa do tríceps.",
            "Deitado, desça a barra em direção à testa flexionando os cotovelos e estenda novamente sem abrir os braços."),
        new("Tríceps corda na polia", "Tríceps", "Permite maior amplitude no final do movimento.",
            "Com a corda na polia alta, empurre para baixo e afaste as pontas no final para contrair mais o tríceps."),
        new("Tríceps banco", "Tríceps", "Peso corporal para tríceps.",
            "Com as mãos no banco e os pés à frente, flexione os cotovelos até cerca de 90° e empurre para subir."),
        new("Tríceps coice com halter", "Tríceps", "Isola o tríceps com o braço elevado.",
            "Tronco inclinado, cotovelo junto ao corpo, estenda o braço para trás e retorne controlando."),
        new("Supino fechado", "Tríceps", "Movimento composto com ênfase no tríceps.",
            "Com a barra e as mãos na largura dos ombros, desça ao peito e empurre mantendo os cotovelos próximos ao corpo."),
        new("Tríceps unilateral na polia", "Tríceps", "Corrige diferenças entre os braços.",
            "Com uma das mãos na alça, estenda o cotovelo mantendo o braço junto ao tronco e retorne devagar."),

        // Antebraço
        new("Rosca de punho com barra", "Antebraço", "Fortalece a parte anterior do antebraço.",
            "Com os antebraços apoiados nas coxas e as palmas para cima, flexione os punhos e desça controlando."),
        new("Rosca inversa com barra", "Antebraço", "Trabalha antebraço e braquiorradial.",
            "Com a pegada pronada (palmas para baixo), flexione os cotovelos mantendo os punhos firmes."),
        new("Extensão de punho com halter", "Antebraço", "Fortalece a parte posterior do antebraço.",
            "Com o antebraço apoiado e a palma para baixo, estenda o punho para cima e desça devagar."),

        // Abdômen
        new("Prancha isométrica", "Abdômen", "Estabiliza o core sem movimento.",
            "Apoie os antebraços e as pontas dos pés, mantenha o corpo reto e contraia o abdômen durante todo o tempo."),
        new("Abdominal crunch", "Abdômen", "Foco na parte superior do abdômen.",
            "Deitado com os joelhos flexionados, eleve levemente o tronco contraindo o abdômen e desça controlando."),
        new("Abdominal remador", "Abdômen", "Combina flexão de tronco e quadril.",
            "Sentado, leve o tronco para trás e traga os joelhos em direção ao peito, como se remasse."),
        new("Elevação de pernas suspenso", "Abdômen", "Trabalha a parte inferior do abdômen.",
            "Pendurado na barra, eleve as pernas estendidas ou flexionadas sem balançar o corpo e desça devagar."),
        new("Abdominal na polia", "Abdômen", "Permite progressão de carga no abdômen.",
            "Ajoelhado diante da polia alta, flexione o tronco em direção ao chão contraindo o abdômen e retorne controlando."),
        new("Prancha lateral", "Abdômen", "Fortalece o core lateral.",
            "Apoie um antebraço no chão, mantenha o corpo alinhado de lado e segure o tempo determinado sem deixar o quadril cair."),
        new("Roda abdominal", "Abdômen", "Exercício avançado de estabilidade do core.",
            "Ajoelhado com a roda à frente, avance o máximo que conseguir sem arquear a lombar e retorne contraindo o abdômen."),
        new("Abdominal bicicleta", "Abdômen", "Trabalha abdômen e oblíquos.",
            "Deitado, alterne o cotovelo em direção ao joelho oposto enquanto estende a outra perna, sem puxar o pescoço."),

        // Cardio
        new("Esteira", "Cardio", "Caminhada ou corrida para condicionamento.",
            "Ajuste velocidade e inclinação conforme o objetivo, mantenha a postura ereta e evite segurar no apoio durante a corrida."),
        new("Bicicleta ergométrica", "Cardio", "Cardio de baixo impacto.",
            "Ajuste o selim na altura do quadril, mantenha os joelhos alinhados e pedale em ritmo constante."),
        new("Elíptico", "Cardio", "Cardio com baixo impacto articular.",
            "Mantenha o tronco ereto, empurre e puxe as alças junto com as pernas e respire de forma ritmada."),
        new("Escada (stair climber)", "Cardio", "Cardio intenso com subida contínua.",
            "Suba em ritmo constante sem apoiar todo o peso nas mãos e mantenha o pé inteiro sobre o degrau."),
        new("Remo ergômetro", "Cardio", "Condicionamento completo com membros superiores e inferiores.",
            "Empurre com as pernas, incline levemente o tronco e puxe a alça até a altura do abdômen; retorne na ordem inversa."),
        new("Pular corda", "Cardio", "Cardio e coordenação.",
            "Mantenha os cotovelos próximos ao corpo, gire a corda pelos punhos e pule baixo, aterrissando na ponta dos pés.")
    ];

    public static void Seed(AtlasDbContext db)
    {
        if (db.Usuarios.Any())
        {
            return;
        }

        var senhaPendente = SegurancaSenha.GerarHash(SenhaPadrao);

        var personal = new PersonalTrainer
        {
            NomeCompleto = "Carlos Mendes",
            Email = "carlos.mendes@atlasct.com.br",
            Telefone = "(14) 99777-0101",
            SenhaHash = senhaPendente,
            DataNascimento = new DateTime(1988, 9, 3),
            RegistroProfissional = "000000-G/SP",
            Especialidade = "Hipertrofia e força",
            CriadoEm = DateTime.UtcNow.AddMonths(-20)
        };

        var administrador = new Administrador
        {
            NomeCompleto = "Administrador Atlas",
            Email = "admin@atlasct.com.br",
            Telefone = "(14) 99999-0001",
            SenhaHash = senhaPendente,
            DataNascimento = new DateTime(1990, 1, 15),
            CriadoEm = DateTime.UtcNow.AddMonths(-24)
        };

        var joao = new Aluno
        {
            NomeCompleto = "João Silva",
            Email = "joao.silva@email.com",
            Telefone = "(11) 99999-1234",
            SenhaHash = senhaPendente,
            DataNascimento = new DateTime(1998, 4, 12),
            Objetivo = "Ganho de massa muscular (+4kg até dezembro)",
            ProximaAvaliacao = new DateTime(2026, 9, 15),
            Personal = personal,
            CriadoEm = DateTime.UtcNow.AddMonths(-17)
        };

        var pedro = new Aluno
        {
            NomeCompleto = "Pedro Santos",
            Email = "pedro.santos@email.com",
            Telefone = "(11) 99999-5678",
            SenhaHash = senhaPendente,
            DataNascimento = new DateTime(2000, 11, 30),
            Objetivo = "Força",
            Personal = personal,
            CriadoEm = DateTime.UtcNow.AddMonths(-10)
        };

        var maria = new Aluno
        {
            NomeCompleto = "Maria Oliveira",
            Email = "maria.oliveira@email.com",
            Telefone = "(11) 99999-9012",
            SenhaHash = senhaPendente,
            DataNascimento = new DateTime(1995, 6, 21),
            Objetivo = "Emagrecimento",
            Personal = personal,
            CriadoEm = DateTime.UtcNow.AddMonths(-7)
        };

        var lucas = new Aluno
        {
            NomeCompleto = "Lucas Souza",
            Email = "lucas.souza@email.com",
            Telefone = "(11) 99999-3456",
            SenhaHash = senhaPendente,
            DataNascimento = new DateTime(1999, 2, 8),
            Objetivo = "Condicionamento",
            Status = StatusConta.Inativa,
            Personal = personal,
            CriadoEm = DateTime.UtcNow.AddMonths(-4)
        };

        var manuela = new Aluno
        {
            NomeCompleto = "Manuela Monteiro",
            Email = "manuela.monteiro@atlas.local",
            Telefone = string.Empty,
            SenhaHash = senhaPendente,
            Status = StatusConta.Ativa,
            CriadoEm = DateTime.UtcNow
        };

        db.AddRange(personal, administrador, joao, pedro, maria, lucas, manuela);

        var catalogo = CatalogoExercicios
            .Select(c => new Exercicio
            {
                Nome = c.Nome,
                GrupoMuscular = c.GrupoMuscular,
                Descricao = c.Descricao,
                Instrucoes = c.Instrucoes
            })
            .ToList();
        db.Exercicios.AddRange(catalogo);

        Exercicio ex(string nome) => catalogo.First(e => e.Nome == nome);

        var treinoA = new Treino
        {
            Aluno = joao,
            Personal = personal,
            Nome = "Treino A",
            Objetivo = "Peito e Tríceps · Hipertrofia",
            Observacoes = "Aquecer 5 min na esteira antes de iniciar. Cadência controlada na fase excêntrica (2s descendo).",
            Publicado = true,
            Ativo = true,
            DataCriacao = DateTime.UtcNow.AddDays(-3)
        };
        treinoA.Itens =
        [
            new TreinoExercicio { Exercicio = ex("Supino reto com barra"), Ordem = 1, Series = 4, Repeticoes = "8-10", Carga = "40 kg", DescansoSegundos = 90 },
            new TreinoExercicio { Exercicio = ex("Supino inclinado com halteres"), Ordem = 2, Series = 4, Repeticoes = "10-12", Carga = "18 kg", DescansoSegundos = 75 },
            new TreinoExercicio { Exercicio = ex("Crucifixo na máquina"), Ordem = 3, Series = 3, Repeticoes = "12-15", Carga = "25 kg", DescansoSegundos = 60 },
            new TreinoExercicio { Exercicio = ex("Tríceps na polia"), Ordem = 4, Series = 4, Repeticoes = "12", Carga = "30 kg", DescansoSegundos = 60 },
            new TreinoExercicio { Exercicio = ex("Tríceps francês"), Ordem = 5, Series = 3, Repeticoes = "10-12", Carga = "15 kg", DescansoSegundos = 60, Observacoes = "Cotovelos travados durante toda a execução." }
        ];

        var treinoB = new Treino
        {
            Aluno = joao,
            Personal = personal,
            Nome = "Treino B",
            Objetivo = "Costas e Bíceps · Hipertrofia",
            Publicado = true,
            Ativo = false,
            DataCriacao = DateTime.UtcNow.AddDays(-10)
        };
        treinoB.Itens =
        [
            new TreinoExercicio { Exercicio = ex("Puxada frontal"), Ordem = 1, Series = 4, Repeticoes = "10", Carga = "45 kg", DescansoSegundos = 90 },
            new TreinoExercicio { Exercicio = ex("Remada baixa no cabo"), Ordem = 2, Series = 4, Repeticoes = "10-12", Carga = "38 kg", DescansoSegundos = 75 },
            new TreinoExercicio { Exercicio = ex("Remada unilateral com halter"), Ordem = 3, Series = 3, Repeticoes = "12", Carga = "22 kg", DescansoSegundos = 60 },
            new TreinoExercicio { Exercicio = ex("Rosca direta na barra"), Ordem = 4, Series = 4, Repeticoes = "10-12", Carga = "20 kg", DescansoSegundos = 60 }
        ];

        var treinoPedro = new Treino
        {
            Aluno = pedro,
            Personal = personal,
            Nome = "Treino A",
            Objetivo = "Corpo inteiro · Força",
            Publicado = true,
            Ativo = true,
            DataCriacao = DateTime.UtcNow.AddDays(-7)
        };
        treinoPedro.Itens =
        [
            new TreinoExercicio { Exercicio = ex("Agachamento livre"), Ordem = 1, Series = 5, Repeticoes = "5", Carga = "80 kg", DescansoSegundos = 150, Observacoes = "Foco em força — progressão de carga semanal." },
            new TreinoExercicio { Exercicio = ex("Supino reto com barra"), Ordem = 2, Series = 5, Repeticoes = "5", Carga = "55 kg", DescansoSegundos = 150 },
            new TreinoExercicio { Exercicio = ex("Leg press 45°"), Ordem = 3, Series = 3, Repeticoes = "10", Carga = "120 kg", DescansoSegundos = 90 }
        ];

        db.Treinos.AddRange(treinoA, treinoB, treinoPedro);

        db.SaveChanges();
    }

    /// <summary>
    /// Sincroniza o catálogo com bancos já existentes: insere os exercícios que
    /// ainda não estão cadastrados e completa descrição/execução dos antigos.
    /// É idempotente (roda a cada startup) e não apaga nem desativa nada, para
    /// que o personal possa montar fichas com todas as opções e o aluno veja o
    /// mesmo catálogo na aba "Exercícios".
    /// </summary>
    public static void SincronizarCatalogoExercicios(AtlasDbContext db)
    {
        var existentes = db.Exercicios.ToList();
        var porNome = existentes.ToDictionary(
            e => e.Nome.Trim(), StringComparer.OrdinalIgnoreCase);

        var adicionados = 0;
        var atualizados = 0;

        foreach (var definicao in CatalogoExercicios)
        {
            if (!porNome.TryGetValue(definicao.Nome, out var atual))
            {
                var novo = new Exercicio
                {
                    Nome = definicao.Nome,
                    GrupoMuscular = definicao.GrupoMuscular,
                    Descricao = definicao.Descricao,
                    Instrucoes = definicao.Instrucoes
                };
                db.Exercicios.Add(novo);
                porNome[definicao.Nome] = novo;
                adicionados++;
                continue;
            }

            // Preenche apenas o que estiver vazio — respeita ajustes já feitos.
            var mudou = false;

            if (string.IsNullOrWhiteSpace(atual.GrupoMuscular) && !string.IsNullOrWhiteSpace(definicao.GrupoMuscular))
            {
                atual.GrupoMuscular = definicao.GrupoMuscular;
                mudou = true;
            }

            if (string.IsNullOrWhiteSpace(atual.Descricao) && !string.IsNullOrWhiteSpace(definicao.Descricao))
            {
                atual.Descricao = definicao.Descricao;
                mudou = true;
            }

            if (string.IsNullOrWhiteSpace(atual.Instrucoes) && !string.IsNullOrWhiteSpace(definicao.Instrucoes))
            {
                atual.Instrucoes = definicao.Instrucoes;
                mudou = true;
            }

            if (mudou)
            {
                atualizados++;
            }
        }

        if (adicionados == 0 && atualizados == 0)
        {
            return;
        }

        db.SaveChanges();
        Console.WriteLine($"[DbSeeder] Catálogo de exercícios sincronizado: {adicionados} novo(s), {atualizados} atualizado(s).");
    }

    /// <summary>
    /// Reparo em bancos criados antes da autenticação: substitui o placeholder
    /// antigo pelo hash da senha padrão, sem recriar nem apagar o banco atual.
    /// </summary>
    public static void CorrigirSenhasPendentes(AtlasDbContext db)
    {
        // A validação do formato do hash é feita em memória (não traduzível p/ SQL);
        // a tabela de usuários é pequena, então carregá-la é barato e seguro.
        var usuarios = db.Usuarios.ToList();
        var pendentes = usuarios
            .Where(u => u.SenhaHash == SenhaPlaceholderAntigo || !SegurancaSenha.EhHashValido(u.SenhaHash))
            .ToList();

        if (pendentes.Count == 0)
        {
            return;
        }

        foreach (var usuario in pendentes)
        {
            usuario.SenhaHash = SegurancaSenha.GerarHash(SenhaPadrao);
        }

        db.SaveChanges();
    }
}
