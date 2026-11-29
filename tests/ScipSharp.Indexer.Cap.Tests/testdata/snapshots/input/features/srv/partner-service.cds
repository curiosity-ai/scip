using { API_PARTNER as external } from './external/partner';
using { Ratings } from '@ext/ratings';

service PartnerService {
  entity Partners as projection on external.Partners {
    key PartnerID as ID,
    Name,
    to_Address.City as city
  };

  /** Ratings come from a package that is not installed. */
  entity Rated as projection on Ratings {
    key ID,
    stars
  };
}
