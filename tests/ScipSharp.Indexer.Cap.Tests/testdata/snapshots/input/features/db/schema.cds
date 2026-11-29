using { cuid, managed, Currency, sap.common.CodeList as CodeList } from '@sap/cds/common';
using { acme.reuse.Address } from '@acme/reuse';

namespace test.library;

/** A book in the library. */
@title: '{i18n>Book}'
entity Books : cuid, managed {
  title    : localized String(111) @mandatory;
  descr    : localized String(1111);
  author   : Association to Authors;
  genre    : Association to Genres;
  stock    : Integer default 0;
  price    : Price;
  currency : Currency;
  status   : BookStatus default #available;
  tags     : many String;
  pages    : Composition of many Pages on pages.book = $self;
  chapters : Composition of many {
    key no : Integer;
    title  : String;
  };
  isLow    : Boolean = stock < 10;
  ![select] : String; // a delimited identifier
}

entity Authors : cuid {
  name    : String(111);
  address : Address;
  born    : Date;
  books   : Association to many Books on books.author = $self;
  /** Number of books in stock, computed. */
  bookCount : Integer = (select count(*) from Books where author.ID = $self.ID);
}

entity Pages {
  key book : Association to Books;
  key no   : Integer;
  text     : LargeString;
}

entity Genres : CodeList {
  key ID   : Integer;
  parent   : Association to Genres;
  children : Composition of many Genres on children.parent = $self;
}

type Price : Decimal(9, 2);

type BookStatus : String enum {
  available = 'A';
  /** Lent to someone. */
  lent      = 'L';
  lost;
}

type Dimensions {
  height : Decimal;
  width  : Decimal;
  unit   : String(3);
}

aspect Measured {
  dimensions : Dimensions;
  weight     : type of Dimensions:height;
}

extend Books with Measured;

extend Authors with {
  @title: '{i18n>Nickname}'
  nickname : String;
}

context library.views {
  @cds.persistence.exists
  entity AuthorsByYear(year : Integer) as select from Authors {
    key ID, name, born
  } where born > :year;

  view BooksWithAuthors as select from Books as b
    left join Authors as a on b.author.ID = a.ID
  {
    key b.ID,
    b.title,
    a.name as authorName,
    b.author_ID,
    b.stock * 2 as doubled : Integer,
    case when b.stock > 100 then 'many' else 'few' end as amount : String
  } where exists b.pages[no > 1] and b.genre.name like '%novel%'
    order by authorName;
}
