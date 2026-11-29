using { CatalogService } from '../srv/catalog-service';
using { test.library.Books } from '../db/schema';

annotate CatalogService.Books with @(
  UI: {
    HeaderInfo: { TypeName: '{i18n>Book}', Title: { Value: title } },
    LineItem: [
      { Value: title, Label: '{i18n>Title}' },
      { Value: authorName },
      { Value: author_ID },
      { Value: genre.name },
    ],
    SelectionFields: [ title, currency_code ],
  },
  Common.SideEffects: { SourceProperties: [stock], TargetEntities: [pages] }
) {
  title  @Common.Label: '{i18n>Title}';
  author @Common.Text: { $value: author.name, ![@UI.TextArrangement]: #TextOnly };
  dimensions {
    height @Measures.Unit: dimensions.unit;
  }
} actions {
  addToCart @(Core.OperationAvailable: ($self.stock > 0)) (quantity @title: '{i18n>Quantity}');
};

annotate CatalogService.Books.texts with {
  locale @title: 'Language';
};

annotate Books:price with @Measures.ISOCurrency: currency_code;

annotate CatalogService.Books.chapters with @UI.LineItem: [{ Value: title }, { Value: up_.title }];
