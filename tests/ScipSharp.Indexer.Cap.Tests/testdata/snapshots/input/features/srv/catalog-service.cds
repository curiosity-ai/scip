using { test.library as lib } from '../db/schema';

@path: '/catalog'
service CatalogService {
  /** Books for browsing. */
  @readonly entity Books as projection on lib.Books {
    *,
    author.name as authorName,
    genre : redirected to Genres,
    author as writer { name, born }
  } excluding { descr, createdBy } actions {
    action addToCart(quantity : Integer @assert.range: [1, 10]) returns Cart;
    function stockLevel() returns Integer;
  };

  entity Authors as projection on lib.Authors;

  entity Genres as projection on lib.Genres;

  type Cart {
    items : many {
      book     : Association to Books;
      quantity : Integer;
    };
  }

  action submitOrder(book : Books:ID, quantity : Integer) returns {
    orderID : UUID;
  };

  event OrderSubmitted : {
    book     : Books:ID;
    quantity : Integer;
  }
}

extend service CatalogService with {
  entity Popular as select from lib.Books mixin {
    toAuthor : Association to Authors on toAuthor.ID = $projection.authorID;
  } into {
    ID,
    title,
    author.ID as authorID,
    toAuthor
  } where stock > 0;
}

extend projection CatalogService.Authors with columns {
  name || ' (' || born || ')' as label : String
}
