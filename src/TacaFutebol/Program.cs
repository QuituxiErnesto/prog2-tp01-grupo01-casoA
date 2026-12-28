var e1 = new Equipa("Barca",5,3,1);
var e2 = new Equipa("Real Madrid",5,3,1);
var j1 = new Jogador("Jose",25,1,"lateral");
var j2 = new Jogador("Andre",18,6,"lateral");
var j3 = new Jogador("Joao",26,5,"lateral");
var j4 = new Jogador("Adao",19,3,"lateral");
var j5 = new Jogador("Bores",22,2,"lateral");
var j6 = new Jogador("Bores",21,4,"Core");

e1.AdicionarMembro(j1);
e1.AdicionarMembro(j2);
e1.AdicionarMembro(j3);
e2.AdicionarMembro(j4);
e2.AdicionarMembro(j5);
e2.AdicionarMembro(j6);

e1.MostarEquipa();
e2.MostarEquipa();
var a1 = new Arbitro("Jose", 25,"Regional");
var jg1 = new Jogo(e1,e2,a1,3,2);
