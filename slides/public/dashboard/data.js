window.data = {
  "example": true,
  "date": "2027-01-08T16:00:00Z",
  "releases": [
    {
      "tag": "v0.1.0",
      "date": "2027-01-04T11:30:00Z",
      "commits": []
    },
    {
      "tag": "v0.2.0",
      "date": "2027-01-04T16:30:00Z",
      "commits": [
        "2027-01-04T13:40:00Z",
        "2027-01-04T15:10:00Z"
      ]
    },
    {
      "tag": "v0.3.0",
      "date": "2027-01-05T16:40:00Z",
      "commits": [
        "2027-01-05T09:20:00Z",
        "2027-01-05T11:00:00Z"
      ]
    },
    {
      "tag": "v0.4.0",
      "date": "2027-01-06T15:00:00Z",
      "commits": [
        "2027-01-05T17:00:00Z",
        "2027-01-06T09:30:00Z",
        "2027-01-06T11:45:00Z",
        "2027-01-06T14:00:00Z"
      ]
    },
    {
      "tag": "v0.5.0",
      "date": "2027-01-07T11:00:00Z",
      "commits": [
        "2027-01-06T16:20:00Z",
        "2027-01-07T09:10:00Z",
        "2027-01-07T10:20:00Z"
      ]
    },
    {
      "tag": "v0.5.1",
      "date": "2027-01-07T12:10:00Z",
      "commits": [
        "2027-01-07T11:50:00Z"
      ]
    },
    {
      "tag": "v0.6.0",
      "date": "2027-01-07T16:45:00Z",
      "commits": [
        "2027-01-07T13:30:00Z",
        "2027-01-07T15:15:00Z"
      ]
    },
    {
      "tag": "v0.6.1",
      "date": "2027-01-08T10:00:00Z",
      "commits": [
        "2027-01-08T09:30:00Z"
      ]
    }
  ],
  "incidents": [
    {
      "release": "v0.5.0",
      "opened": "2027-01-07T11:15:00Z",
      "fixedBy": "v0.5.1"
    }
  ],
  "dora": {
    "leadTimeHours": 2.8333333333333335,
    "releasesPerDay": 1.7777777777777777,
    "recoveryHours": 0.9166666666666666,
    "failRate": 0.125,
    "reworkRate": 0.125
  },
  "space": {
    "satisfaction": 4,
    "lowest": 2,
    "firstReviewHours": 1.625,
    "pipelineMinutes": 4
  },
  "code": [
    {
      "nom": "Lignes couvertes",
      "depart": "89 %",
      "actuel": "95 %"
    },
    {
      "nom": "Branches couvertes",
      "depart": "78 %",
      "actuel": "93 %"
    },
    {
      "nom": "Mutants tués",
      "depart": "43 %",
      "actuel": "97 %"
    },
    {
      "nom": "Mutants tués, sans les données de départ",
      "depart": "57 %",
      "actuel": "91 %"
    },
    {
      "nom": "Tests du parc",
      "depart": "3",
      "actuel": "49"
    },
    {
      "nom": "Avertissements ESLint",
      "depart": "6",
      "actuel": "6"
    }
  ]
}
