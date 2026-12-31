#import "@preview/orange-book:0.7.1": book, part as book-part, chapter, appendices

#let navy = rgb("#173451")
#let teal = rgb("#287773")
#let charcoal = rgb("#41464C")

// Orange Book builds each contents part heading from two tinted boxes.
#let part-label(width, color, body) = box(
  width: width,
  inset: (top: 7pt, bottom: 5pt),
  stroke: (bottom: 0.6pt + teal.lighten(45%)),
  {
    show regex(".+"): match => text(fill: color, weight: "bold", size: 14pt, match.text)
    body
  },
)
#show box.where(fill: charcoal.lighten(80%)): it => {
  part-label(it.width, teal, it.body.body)
}
#show box.where(fill: charcoal.lighten(60%)): it => {
  part-label(it.width, navy, it.body.body)
}

#show: book.with(
  title: [$title$],
  author: "$for(by-author)$$it.name.literal$$sep$, $endfor$",
  date: "$date$",
  main-color: charcoal,
  outline-depth: $toc-depth$,
)

#show heading.where(level: 1): set text(fill: navy)

// Keep Pandoc's highlighted lines and line numbers inside a new frame.
#let highlight = Skylighting
#let Skylighting(..args) = block(
  width: 100%,
  fill: rgb("#E5EAF0"),
  stroke: (left: 2pt + navy),
  inset: 10pt,
  radius: (right: 2pt),
  highlight(..args).body,
)

// Keep Orange Book's part numbering and outline, omitting its full-page tint.
#let part(title) = {
  show block.where(width: 100%, height: 100%): none
  // Quarto strips the trailing hash when it turns this part into a heading.
  book-part(if title == [Modern C] { [Modern C\#] } else { title })
}
